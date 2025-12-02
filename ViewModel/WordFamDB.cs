using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class WordFamDB : BaseDB
    {
        public WordFamList SelectAll()
        {
            command.CommandText = $"SELECT * FROM WordFamTBL";
            WordFamList groupList = new WordFamList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WordFam wf = entity as WordFam;
            wf.Desc = reader["desc"].ToString();
            base.CreateModel(entity);
            return wf;
        }
        public override BaseEntity NewEntity()
        {
            return new WordFam();
        }
        static private WordFamList list = new WordFamList();

        public static WordFam SelectById(int id)
        {
            WordFamDB db = new WordFamDB();
            list = db.SelectAll();

            WordFam g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordFam c = entity as WordFam;
            if (c != null)
            {
                string sqlStr = $"DELETE FROM WordFamTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordFam c = entity as WordFam;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  WordFamTBL ([desc]) VALUES (@cdesc)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cdesc", c.Desc));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            WordFam c = entity as WordFam;
            if (c != null)
            {
                string sqlStr = $"UPDATE WordFamTBL  SET [desc]=@desc WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@desc", c.Desc));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }

            //string sqlStr = $"UPDATE RolesTBL  SET [Desc]=@desc WHERE ID=@id";

            //command.CommandText = sqlStr;
            //command.Parameters.Add(new OleDbParameter("@desc", c.Desc));
            //command.Parameters.Add(new OleDbParameter("@id", c.Id));
        }

        //שלב ב
        //protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    City c = entity as City;
        //    if (c != null)
        //    {
        //        string sqlStr = $"DELETE FROM CityTbl where id=@pid";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@pid", c.Id));
        //    }
        //}
        //protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    City c = entity as City;
        //    if (c != null)
        //    {
        //        string sqlStr = $"Insert INTO  CityTbl (CityName) VALUES (@cName)";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.CityName));
        //    }
        //}

        //protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    City c = entity as City;
        //    if (c != null)
        //    {
        //        string sqlStr = $"UPDATE CityTbl  SET CityName=@cName WHERE ID=@id";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.CityName));
        //        command.Parameters.Add(new OleDbParameter("@id", c.Id));
        //    }
        //}
    }
}
