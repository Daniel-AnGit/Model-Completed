using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserStatusDB : BaseDB
    {
        public UserStatusList SelectAll()
        {
            command.CommandText = $"SELECT * FROM UserStatusTBL";
            UserStatusList groupList = new UserStatusList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            UserStatus ust = entity as UserStatus;
            ust.UserId = UserDB.SelectById((int)reader["userId"]);
            ust.LessonId = LessonDB.SelectById((int)reader["lessonId"]);
            ust.LastAccessDate = Convert.ToDateTime(reader["lastAccessDate"]);
            ust.Progress = Convert.ToInt32(reader["progress"]); ;
            ust.LastStep = Convert.ToInt32(reader["lastStep"]);
            base.CreateModel(entity);
            return ust;
        }
        public override BaseEntity NewEntity()
        {
            return new UserStatus();
        }
        static private UserStatusList list = new UserStatusList();

        public static UserStatus SelectById(int id)
        {
            UserStatusDB db = new UserStatusDB();
            list = db.SelectAll();

            UserStatus g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            UserStatus c = entity as UserStatus;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM UserStatusTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            UserStatus c = entity as UserStatus;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  UserStatusTBL (userId, lessonId, lastAccessDate, progress, lastStep) " +
                    $"VALUES (@cuserId, @clessonId, @clastAccessDate, @cprogress, @clastStep)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cuserId", c.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@clessonId", c.LessonId.Id));
                command.Parameters.Add(new OleDbParameter("@clastAccessDate", c.LastAccessDate));
                command.Parameters.Add(new OleDbParameter("@cprogress", c.Progress));
                command.Parameters.Add(new OleDbParameter("@clastStep", c.LastStep));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            UserStatus c = entity as UserStatus;
            if (c != null)
            {
                string sqlStr = $"UPDATE UserStatusTBL  SET UserId=@userId, LessonId=@lessonId, " +
                                $"lastAccessDate=@lastAccessDate, Progress=@progress, LastStep=@lastStep WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@userId", c.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@lessonId", c.LessonId.Id));
                OleDbParameter dateParam = new OleDbParameter("@lastAccessDate", OleDbType.DBDate);
                dateParam.Value = c.LastAccessDate.Date;
                command.Parameters.Add(dateParam);
                command.Parameters.Add(new OleDbParameter("@progress", c.Progress));
                command.Parameters.Add(new OleDbParameter("@lastStep", c.LastStep));

                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

    }
}
