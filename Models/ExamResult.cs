using System.ComponentModel.DataAnnotations;

namespace Assesment.Models
{
    public class ExamResult
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }

        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        [Range(0, 100)]
        public int Score { get; set; }

        public DateTime CompletedDate { get; set; } = DateTime.Now;
    }
}