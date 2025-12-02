using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Word : BaseEntity
    {
        private string wordTxt;
        private string englishTrl;
        private string wordType;
        private Difficulty difficultyId;
        private WordFam wordFamId;

        public string WordTxt { get => wordTxt; set => wordTxt = value; }
        public string EnglishTrl { get => englishTrl; set => englishTrl = value; }
        public string WordType { get => wordType; set => wordType = value; }
        public Difficulty DifficultyId { get => difficultyId; set => difficultyId = value; }
        public WordFam WordFamId { get => wordFamId; set => wordFamId = value; }
    }
}
