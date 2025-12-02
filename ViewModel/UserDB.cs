using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserDB : PersonDB
    {
        public UserList SelectAll()
        {
            command.CommandText = $" SELECT PersonTBL.id, PersonTBL.username, PersonTBL.passCode, " +
                                  $" PersonTBL.languageId, UserTBL.joinDate " +
                                  $" FROM (PersonTBL INNER JOIN UserTBL ON PersonTBL.id = UserTBL.id)";
            UserList groupList = new UserList(base.Select());
            return groupList;
        }
       
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User u = entity as User;
            u.JoinDate = Convert.ToDateTime(reader["joinDate"]);
            base.CreateModel(entity);
            return u;
        }
        public override BaseEntity NewEntity()
        {
            return new User();
        }
        static private UserList list = new UserList();

        public static User SelectById(int id)
        {
            UserDB db = new UserDB();
            list = db.SelectAll();

            User g = list.Find(item => item.Id == id);
            return g;
        }
        public override void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
                deleted.Add(new ChangeEntity(base.CreateDeletedSQL, entity));
            }
        }

        public override void Update(BaseEntity entity)
        {
            User user = entity as User;
            if (user != null)
            {
                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
            }
        }
        public override void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                inserted.Add(new ChangeEntity(base.CreateInsertdSQL, entity));
                inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));
            }
        }
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            User c = entity as User;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM UserTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            User user = entity as User;
            if (user != null)
            {
                string sqlStr = $"Insert INTO  UserTBL (id, joinDate)" +
                                "VALUES (@id,@joinDate)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", user.Id));
                command.Parameters.Add(new OleDbParameter("@joinDate", user.JoinDate));
            }

        }
        
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            User c = entity as User;
            if (c != null)
            {
                string sqlStr = $"UPDATE UserTBL  SET joindate=? WHERE ID=@id";

                command.CommandText = sqlStr;
                OleDbParameter dateParam = new OleDbParameter("@cjoindate", OleDbType.DBDate);
                dateParam.Value = c.JoinDate.Date;
                command.Parameters.Add(dateParam);
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }
    }
}

