using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hmwk050525.data
{
    public class Answer
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime DatePosted { get; set; }
        public int QuestionId { get; set; }

        public Question Question { get; set; }
        public int PersonId { get; set; }
        public Person Person { get; set; }
    }
}
