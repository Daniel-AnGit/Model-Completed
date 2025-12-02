using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GameForLesson : BaseEntity
    {
        private Lesson lessonId;
        private Game gameId;

        public Lesson LessonId { get => lessonId; set => lessonId = value; }
        public Game GameId { get => gameId; set => gameId = value; }
    }
}
