using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordComp : BaseEntity
    {
        private User userId;
        private Word wordId;

        public User UserId { get => userId; set => userId = value; }
        public Word WordId { get => wordId; set => wordId = value; }
    }
}
