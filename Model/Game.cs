using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Game : BaseEntity
    {
        private string desc;
        private Lesson lessonId;

        public string Desc { get => desc; set => desc = value; }
    }
}
