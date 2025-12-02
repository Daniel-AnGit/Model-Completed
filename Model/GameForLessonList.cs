using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GameForLessonList : List<GameForLesson>
    {
        public GameForLessonList() { }
        public GameForLessonList(IEnumerable<GameForLesson> list) : base(list) { }
        public GameForLessonList(IEnumerable<BaseEntity> list) : base(list.Cast<GameForLesson>().ToList()) { }
    }


}
