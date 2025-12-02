using Model;
using System.Runtime.Intrinsics.Arm;
using ViewModel;

namespace Test
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Language

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("LanguageTBL");
            Console.ResetColor();


            LanguageDB lngdb = new();
            LanguageList lngList = lngdb.SelectAll();
            foreach (Language c in lngList)
                Console.WriteLine(c.Name);

            Language lanToInsert = new Language
            {
                Name = "AAABBB"
            };

            lngdb.Insert(lanToInsert);
            int x = lngdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            lngList = lngdb.SelectAll();

            Language lng = lngList[lngList.Count - 1];
            lng.Name += "aaa";
            lngdb.Update(lng);
            int y = lngdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            lngList = lngdb.SelectAll();

            lngdb.Delete(lng);
            int z = lngdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Difficulty

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("DifficultyTBL");
            Console.ResetColor();

            DifficultyDB ddb = new();
            DifficultyList dList = ddb.SelectAll();
            foreach (Difficulty c in dList)
                Console.WriteLine(c.Status);

            Difficulty difToInsert = new Difficulty
            {
                Status = "AAABBB"
            };

            ddb.Insert(difToInsert);
            int x1 = ddb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            dList = ddb.SelectAll();

            Difficulty dif = dList[dList.Count - 1];
            dif.Status += "aaa";
            ddb.Update(dif);
            int y1 = ddb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            dList = ddb.SelectAll();

            ddb.Delete(dif);
            int z1 = ddb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Game

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("GameTBL");
            Console.ResetColor();

            GameDB gdb = new();
            GameList gList = gdb.SelectAll();
            foreach (Game c in gList)
            {
                Console.WriteLine(c.Desc);
            }

            Game gameToInsert = new Game
            {
                Desc = "AAABBB"
            };

            gdb.Insert(gameToInsert);
            int x2 = gdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            gList = gdb.SelectAll();

            Game game = gList[gList.Count - 1];
            game.Desc += "aaa";
            gdb.Update(game);
            int y2 = gdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            gList = gdb.SelectAll();

            gdb.Delete(game);
            int z2 = gdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region WordFam
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("WordFamTBL");
            Console.ResetColor();

            WordFamDB wfdb = new();
            WordFamList wfList = wfdb.SelectAll();
            foreach (WordFam c in wfList)
                Console.WriteLine(c.Desc);

            WordFam wFamToInsert = new WordFam
            {
                Desc = "AAABBB"
            };

            wfdb.Insert(wFamToInsert);
            int x3 = wfdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            wfList = wfdb.SelectAll();

            WordFam wordFam = wfList[wfList.Count - 1];
            wordFam.Desc += "aaa";
            wfdb.Update(wordFam);
            int y3 = wfdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            wfList = wfdb.SelectAll();

            wfdb.Delete(wordFam);
            int z3 = wfdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Lesson

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("LessonTBL");
            Console.ResetColor();

            LessonDB ldb = new();
            LessonList lList = ldb.SelectAll();
            foreach (Lesson c in lList)
                Console.WriteLine(c.WordFamId.Desc);

            Lesson lessonToInsert = new Lesson
            {
                WordFamId = wfList[1]
            };

            ldb.Insert(lessonToInsert);
            int x6 = ldb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            lList = ldb.SelectAll();

            Lesson lesson = lList[lList.Count - 1];
            lesson.WordFamId.Id = 2;
            ldb.Update(lesson);
            int y6 = ldb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            lList = ldb.SelectAll();

            ldb.Delete(lesson);
            int z6 = ldb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");
            #endregion

            #region GameForLesson

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("GameForLessonTBL");
            Console.ResetColor();


            GameForLessonDB gfldb = new();
            GameForLessonList gflList = gfldb.SelectAll();
            foreach (GameForLesson c in gflList)
            {
                Console.WriteLine(c.LessonId.WordFamId.Desc);
                Console.WriteLine(c.GameId.Desc);
            }

            GameForLesson gameForLessonToInsert = new GameForLesson
            {
                LessonId = lList[0],
                GameId = gList[0]
            };

            gfldb.Insert(gameForLessonToInsert);
            int x7 = gfldb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            gflList = gfldb.SelectAll();

            GameForLesson gfl = gflList[gflList.Count - 1];
            gfl.GameId.Id = 2;
            gfldb.Update(gfl);
            int y7 = gfldb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            gflList = gfldb.SelectAll();

            gfldb.Delete(gfl);
            int z7 = gfldb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region User

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("UserTBL");
            Console.ResetColor();

            UserDB udb = new();
            UserList uList = udb.SelectAll();
            foreach (User c in uList)
                Console.WriteLine(c.JoinDate);

            User userToInsert = new User
            {
                Username = "AAABBB",
                PassCode = "1245",
                LanguageId = lngList[0],
                JoinDate = new DateTime(2005, 01, 10),
            };

            udb.Insert(userToInsert);
            int x8 = udb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            uList = udb.SelectAll();

            User user = uList[uList.Count - 1];
            user.JoinDate = new DateTime(2000, 03, 04);
            udb.Update(user);
            int y8 = udb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            uList = udb.SelectAll();

            udb.Delete(user);
            int z8 = udb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Points

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("PointsTBL");
            Console.ResetColor();

            PointsDB ptdb = new();
            PointsList ptList = ptdb.SelectAll();
            foreach (Points c in ptList)
            {
                Console.WriteLine(c.GameId.Desc);
                Console.WriteLine(c.UserId.Username);

            }

            Points pointsToInsert = new Points
            {
                GameId = gList[0],
                UserId = uList[1]
            };

            ptdb.Insert(pointsToInsert);
            int x9 = ptdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            ptList = ptdb.SelectAll();

            Points pt = ptList[ptList.Count - 1];
            pt.GameId.Id = 2;
            ptdb.Update(pt);
            int y9 = ptdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            ptList = ptdb.SelectAll();

            ptdb.Delete(pt);
            int z9 = ptdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");
            #endregion

            #region Person

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("PersonTBL");
            Console.ResetColor();

            PersonDB pdb = new();
            PersonList pList = pdb.SelectAll();
            foreach (Person c in pList)
            {
                Console.WriteLine(c.Username);
                Console.WriteLine(c.PassCode);
                Console.WriteLine(c.LanguageId.Name);
            }


            Person personToInsert = new Person
            {
                Username = "AAABBB",
                PassCode = "5432",
                LanguageId = lngList[0]

            };

            pdb.Insert(personToInsert);
            int x10 = pdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            pList = pdb.SelectAll();

            Person person = pList[pList.Count - 1];
            person.Username += "aaa";
            pdb.Update(person);
            int y10 = pdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            pList = pdb.SelectAll();

            pdb.Delete(person);
            int z10 = pdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Roles

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("RolesTBL");
            Console.ResetColor();

            RolesDB rdb = new();
            RolesList rList = rdb.SelectAll();
            foreach (Roles c in rList)
                Console.WriteLine(c.Desc);

            Roles rolesToInsert = new Roles
            {
                Desc = "AAABBB"
            };

            rdb.Insert(rolesToInsert);
            int x11 = rdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            rList = rdb.SelectAll();

            Roles roles = rList[rList.Count - 1];
            roles.Desc += "aaa";
            rdb.Update(roles);
            int y11 = rdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            rList = rdb.SelectAll();

            rdb.Delete(roles);
            int z11 = rdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Admin

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("AdminTBL");
            Console.ResetColor();

            AdminDB adb = new();
            AdminList aList = adb.SelectAll();
            foreach (Admin c in aList)
            {
                Console.WriteLine(c.AccessLevel);
                Console.WriteLine(c.RoleId.Desc);
            }

            Admin adminToInsert = new Admin
            {
                Username = "AAABBB",
                PassCode = "1245",
                LanguageId = lngList[0],
                AccessLevel = 5,
                RoleId = rList[0]
            };

            adb.Insert(adminToInsert);
            int x12 = adb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            aList = adb.SelectAll();

            Admin adm = aList[aList.Count - 1];
            adm.AccessLevel = 6;
            adb.Update(adm);
            int y12 = adb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            aList = adb.SelectAll();

            adb.Delete(adm);
            int z12 = adb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region UserStatus

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("UserStatusTBL");
            Console.ResetColor();

            UserStatusDB usdb = new();
            UserStatusList usList = usdb.SelectAll();
            foreach (UserStatus c in usList)
            {
                Console.WriteLine(c.UserId.Username);
                Console.WriteLine(c.LessonId.WordFamId.Desc);
                Console.WriteLine(c.LastAccessDate);
                Console.WriteLine(c.Progress);
                Console.WriteLine(c.LastStep);
            }

            UserStatus userStatToInsert = new UserStatus
            {
                UserId = uList[1],
                LessonId = lList[0],
                LastAccessDate = new DateTime(2000, 04, 03),
                Progress = 50,
                LastStep = 2
            };

            usdb.Insert(userStatToInsert);
            int x13 = usdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            usList = usdb.SelectAll();

            UserStatus userStat = usList[usList.Count - 1];
            userStat.LastAccessDate = new DateTime(1900, 04, 03);
            usdb.Update(userStat);
            int y13 = usdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            usList = usdb.SelectAll();

            usdb.Delete(userStat);
            int z13 = usdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region Word

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("WordTBL");
            Console.ResetColor();

            WordDB wdb = new();
            WordList wList = wdb.SelectAll();
            foreach (Word c in wList)
            {
                Console.WriteLine(c.WordTxt);
                Console.WriteLine(c.EnglishTrl);
                Console.WriteLine(c.WordType);
                Console.WriteLine(c.DifficultyId.Status);
                Console.WriteLine(c.WordFamId.Desc);
            }

            Word wordToInsert = new Word
            {
                WordTxt = "אאאבבב",
                EnglishTrl = "AAABBB",
                WordType = "Noun",
                DifficultyId = dList[0],
                WordFamId = wfList[0]

            };

            wdb.Insert(wordToInsert);
            int x14 = wdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            wList = wdb.SelectAll();

            Word word = wList[wList.Count - 1];
            word.WordTxt += "aaa";
            wdb.Update(person);
            int y14 = wdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            wList = wdb.SelectAll();

            wdb.Delete(word);
            int z14 = wdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

            #region WordComp

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("WordCompTBL");
            Console.ResetColor();


            WordCompDB wcdb = new();
            WordCompList wcList = wcdb.SelectAll();
            foreach (WordComp c in wcList)
            {
                Console.WriteLine(c.UserId.Username);
                Console.WriteLine(c.WordId.WordTxt);
            }

            WordComp wordCompToInsert = new WordComp
            {
                UserId = uList[1],
                WordId = wList[0]
            };

            wcdb.Insert(wordCompToInsert);
            int x15 = wcdb.SaveChanges();
            Console.WriteLine($"{x} rows were inserted");

            wcList = wcdb.SelectAll();

            WordComp wordcpl = wcList[wcList.Count - 1];
            wordcpl.UserId.Id = 2;
            wcdb.Update(wordcpl);
            int y15 = wcdb.SaveChanges();
            Console.WriteLine($"{y} rows were updated");

            wcList = wcdb.SelectAll();

            wcdb.Delete(wordcpl);
            int z15 = wcdb.SaveChanges();
            Console.WriteLine($"{z} rows were deleted");

            #endregion

        }
    }
}
