using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Person : BaseEntity
    {
        private string username;
        private string passCode;
        private Language languageId;

        public string Username { get => username; set => username = value; }
        public string PassCode { get => passCode; set => passCode = value; }
        public Language LanguageId { get => languageId; set => languageId = value; }
    }
}
