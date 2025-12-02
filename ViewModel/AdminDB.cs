using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class AdminDB : PersonDB
    {
        public AdminList SelectAll()
        {
            command.CommandText = $" SELECT AdminTBL.AccessLevel, AdminTBL.roleId, PersonTBL.id, PersonTBL.username, " +
                                  $" PersonTBL.passCode, PersonTBL.languageId " +
                                  $" FROM (AdminTBL INNER JOIN PersonTBL ON AdminTBL.id = PersonTBL.id)";
            AdminList groupList = new AdminList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Admin ad = entity as Admin;
            ad.AccessLevel = Convert.ToInt32(reader["AccessLevel"]);
            ad.RoleId = RolesDB.SelectById((int)reader["roleId"]);

            base.CreateModel(entity);
            return ad;
        }
        public override BaseEntity NewEntity()
        {
            return new Admin();
        }
        static private AdminList list = new AdminList();

        public static Admin SelectById(int id)
        {
            AdminDB db = new AdminDB();
            list = db.SelectAll();

            Admin g = list.Find(item => item.Id == id);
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
            Admin student = entity as Admin;
            if (student != null)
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
            Admin c = entity as Admin;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM AdminTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Admin adm = entity as Admin;
            if (adm != null)
            {
                string sqlStr = $"Insert INTO  AdminTBL (id, AccessLevel, roleId)" +
                                "VALUES (@id,@AccessLevel,@roleId)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", adm.Id));
                command.Parameters.Add(new OleDbParameter("@AccessLevel", adm.AccessLevel));
                command.Parameters.Add(new OleDbParameter("@roleId", adm.RoleId.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Admin c = entity as Admin;
            if (c != null)
            {
                string sqlStr = $"UPDATE AdminTBL  SET accesslevel=@caccesslvl, roleid=@croleid WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@caccesslvl", c.AccessLevel));
                command.Parameters.Add(new OleDbParameter("@croleid", c.RoleId.Id));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }
    }
}
