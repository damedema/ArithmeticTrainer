
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace ArithmeticTrainer.Core
{
    public class Test
    {
        public int Id {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public Question Questions { get; set; }
    }
    public class Question
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string Text { get; set; }
        public string CorrectAnswer { get; set; }
        public string WrongAnswers { get; set; }
        public enum OperationType
        {
            Add, Subtract, Multiply, Divide
        }
        public override string ToString()
        {
            return $"{Text}\n\n\n#1)  {CorrectAnswer}\n#2)  {WrongAnswers}";
        }
    }
    public class AnswerOption
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Text { get; set; }
    }
    public class ArithmeticTrainerContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Kosikov");
        public DbSet<Test> Test { get; set; }
        public DbSet<Question> Question { get; set; }
        public DbSet<AnswerOption> AnswerOption { get; set; }
    }
}
