using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Points : BaseEntity
    {
        private Game gameId;
        private User userId;

        public Game GameId { get => gameId; set => gameId = value; }
        public User UserId { get => userId; set => userId = value; }
    }
}
