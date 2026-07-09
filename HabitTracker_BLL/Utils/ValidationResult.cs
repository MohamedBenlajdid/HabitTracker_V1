using System.Collections.Generic;
using System.Linq;

namespace HabitTracker.BLL.Utils
{
    public class ValidationResult
    {
        private readonly List<string> _errors = new List<string>();

        public bool IsSuccess => _errors.Count == 0;
        public List<string> Errors => _errors;

        public void Add(string error) => _errors.Add(error);

        public static ValidationResult Success() => new ValidationResult();
    }
}