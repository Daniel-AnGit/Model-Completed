using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class WordCompDB : BaseDB
    {
        public WordCompList SelectAll()
        {
            command.CommandText = $"SELECT * FROM WordCompTBL";
            WordCompList pList = new WordCompList(base.Select());
            return pList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WordComp wc = entity as WordComp;
            wc.UserId = UserDB.SelectById((int)reader["userId"]);
            wc.WordId = WordDB.SelectById((int)reader["wordId"]);
            base.CreateModel(entity);
            return wc;
        }
        public override BaseEntity NewEntity()
        {
            return new WordComp();
        }
        static private WordCompList list = new WordCompList();
        public static WordComp SelectById(int id)
        {
            WordCompDB db = new WordCompDB();
            list = db.SelectAll();

            WordComp g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordComp c = entity as WordComp;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM WordCompTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordComp c = entity as WordComp;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  WordCompTBL (userId, wordId) VALUES (@cuserId, @cwordId)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cuserId", c.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@cwordId", c.WordId.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordComp c = entity as WordComp;
            if (c != null)
            {
                string sqlStr = $"UPDATE WordCompTBL  SET userId=@userId, wordId=@wordId WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@userId", c.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@wordId", c.WordId.Id));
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
