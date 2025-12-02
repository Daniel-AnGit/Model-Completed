using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class WordDB : BaseDB
    {
        public WordList SelectAll()
        {
            command.CommandText = $"SELECT * FROM WordTBL";
            WordList groupList = new WordList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Word w = entity as Word;
            w.WordTxt = reader["wordTxt"].ToString();
            w.EnglishTrl = reader["englishTrl"].ToString();
            w.WordType = reader["type"].ToString();
            w.DifficultyId = DifficultyDB.SelectById((int)reader["difficultyId"]);
            w.WordFamId = WordFamDB.SelectById((int)reader["wordFamId"]);
            base.CreateModel(entity);
            return w;
        }
        public override BaseEntity NewEntity()
        {
            return new Word();
        }
        static private WordList list = new WordList();

        public static Word SelectById(int id)
        {
            WordDB db = new WordDB();
            list = db.SelectAll();

            Word g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Word c = entity as Word;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM WordTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Word c = entity as Word;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  WordTBL (wordTxt, englishTrl, type, difficultyId, wordFamId) " +
                    $"VALUES (@cwordTxt, @cenglishTrl, @ctype, @cdifficultyId, @cwordFamId)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cwordTxt", c.WordTxt));
                command.Parameters.Add(new OleDbParameter("@cenglishTrl", c.EnglishTrl));
                command.Parameters.Add(new OleDbParameter("@ctype", c.WordType));
                command.Parameters.Add(new OleDbParameter("@cdifficultyId", c.DifficultyId.Id));
                command.Parameters.Add(new OleDbParameter("@cwordFamId", c.WordFamId.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Word c = entity as Word;
            if (c != null)
            {
                string sqlStr = $"UPDATE WordTBL  SET wordTxt=@cwordTxt, englishTrl=@cenglishTrl, " +
                                $"type=@ctype, difficultyId=@cdifficultyId, wordFamId=@cwordFamId WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cwordTxt", c.WordTxt));
                command.Parameters.Add(new OleDbParameter("@cenglishTrl", c.EnglishTrl));
                command.Parameters.Add(new OleDbParameter("@ctype", c.WordType));
                command.Parameters.Add(new OleDbParameter("@cdifficultyId", c.DifficultyId.Id));
                command.Parameters.Add(new OleDbParameter("@cwordFamId", c.WordFamId.Id));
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
