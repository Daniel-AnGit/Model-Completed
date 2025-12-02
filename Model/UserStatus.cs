using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserStatus : BaseEntity
    {
        private User userId;
        private Lesson lessonId;
        private DateTime lastAccessDate;
        private int progress;
        private int lastStep;

        public User UserId { get => userId; set => userId = value; }
        public Lesson LessonId { get => lessonId; set => lessonId = value; }
        public DateTime LastAccessDate { get => lastAccessDate; set => lastAccessDate = value; }
        public int Progress { get => progress; set => progress = value; }
        public int LastStep { get => lastStep; set => lastStep = value; }
    }
}
