using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class PointsDB : BaseDB
    {
        public PointsList SelectAll()
        {
            command.CommandText = $"SELECT * FROM PointsTBL";
            PointsList pList = new PointsList(base.Select());
            return pList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Points p = entity as Points;
            p.GameId = GameDB.SelectById((int)reader["gameId"]);
            p.UserId = UserDB.SelectById((int)reader["userId"]);
            base.CreateModel(entity);
            return p;
        }
        public override BaseEntity NewEntity()
        {
            return new Points();
        }
        static private PointsList list = new PointsList();
        public static Points SelectById(int id)
        {
            PointsDB db = new PointsDB();
            list = db.SelectAll();

            Points g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Points c = entity as Points;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM PointsTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Points c = entity as Points;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  PointsTBL (gameId, userId) VALUES (@cgameId, @cuserId)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cgameId", c.GameId.Id));
                command.Parameters.Add(new OleDbParameter("@cuserId", c.UserId.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Points c = entity as Points;
            if (c != null)
            {
                string sqlStr = $"UPDATE PointsTBL  SET gameId=@gameId, userId=@userId WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@gameId", c.GameId.Id));
                command.Parameters.Add(new OleDbParameter("@userId", c.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        //שלב ב
        //protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"DELETE FROM PersonTbl where id=@pid";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@pid", c.Id));
        //    }
        //}
        //protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"Insert INTO  PersonTbl (PersonName) VALUES (@cName)";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.PersonName));
        //    }
        //}

        //protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"UPDATE PersonTbl  SET PersonName=@cName WHERE ID=@id";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.PersonName));
        //        command.Parameters.Add(new OleDbParameter("@id", c.Id));
        //    }
        //}
    }
}
