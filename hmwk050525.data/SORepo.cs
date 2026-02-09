using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hmwk050525.data
{
    public class SORepo
    {
        private readonly string _connectionString;
        public SORepo(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddUser(Person person, string password)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            person.PasswordHash = hash;
            using var ctx = new StackOverflowDataContext(_connectionString);
            ctx.People.Add(person);
            ctx.SaveChanges();
        }
        public Person Login(string email, string password)
        {
            var person = GetByEmail(email);
            if (person == null)
            {
                return null;
            }

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, person.PasswordHash);
            if (isValidPassword)
            {
                return person; //success!!
            }

            return null;
        }

        public Person GetByEmail(string email)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            return ctx.People.FirstOrDefault(u => u.Email == email);
        }

        public bool EmailExists(string email)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            return ctx.People.Any(u => u.Email == email);
        }
        public List<Question> AllQuestions()
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            return ctx.Questions.Include(q => q.QuestionsTags).ThenInclude(qt => qt.Tag).ToList();
        }
        public Question GetQuestion(int id)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            return ctx.Questions.Where(q => q.Id == id).Include(q => q.QuestionsTags).ThenInclude(qt => qt.Tag).Include(q => q.Person).Include(q => q.Answers).FirstOrDefault();
        }
        public void AddQuestion(Question question, List<string> tags)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            ctx.Questions.Add(question);
            ctx.SaveChanges();
            foreach (string tag in tags)
            {
                Tag t = GetTag(tag);
                int tagId;
                if (t == null)
                {
                    tagId = AddTag(tag);
                }
                else
                {
                    tagId = t.Id;
                }
                ctx.QuestionsTags.Add(new QuestionsTags
                {
                    QuestionId = question.Id,
                    TagId = tagId
                });
            }
            ctx.SaveChanges();
        }
        private Tag GetTag(string name)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            return ctx.Tags.FirstOrDefault(t => t.Name == name);
        }
        public int AddTag(string name)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            var tag = new Tag { Name = name };
            ctx.Tags.Add(tag);
            ctx.SaveChanges();
            return tag.Id;
        }
        public void AddAnAnswer(Answer answer)
        {
            using var ctx = new StackOverflowDataContext(_connectionString);
            ctx.Answers.Add(answer);
            ctx.SaveChanges();
        }
    }
}
