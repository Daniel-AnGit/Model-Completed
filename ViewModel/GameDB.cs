using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GameDB : BaseDB
    {
        public GameList SelectAll()
        {
            command.CommandText = $"SELECT * FROM GameTBL";
            GameList pList = new GameList(base.Select());
            return pList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Game g = entity as Game;
            g.Desc = reader["desc"].ToString();
            base.CreateModel(entity);
            return g;
        }
        public override BaseEntity NewEntity()
        {
            return new Game();
        }
        static private GameList list = new GameList();
        public static Game SelectById(int id)
        {
            GameDB db = new GameDB();
            list = db.SelectAll();

            Game g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Game c = entity as Game;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM GameTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Game c = entity as Game;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  GameTBL ([desc]) VALUES (@cdesc)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cdesc", c.Desc));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Game c = entity as Game;
            if (c != null)
            {
                string sqlStr = $"UPDATE GameTBL  SET [desc]=@cdesc WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cdesc", c.Desc));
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
