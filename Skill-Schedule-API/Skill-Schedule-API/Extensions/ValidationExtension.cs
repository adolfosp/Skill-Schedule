using System.Text;
using FluentValidation.Results;

namespace SkillScheduleAPI.Extensions;

public static class ValidationExtension
{
    extension(List<ValidationFailure> validationFailures)
    {
        public string GetErrorMessages()
        {
            StringBuilder stringBuilder = new();
            foreach (ValidationFailure? validationError in validationFailures)
            {
                if (!string.IsNullOrEmpty(validationError.ErrorMessage))
                {
                    _ = stringBuilder.AppendLine(validationError.ErrorMessage);
                }
            }
            return stringBuilder.ToString();
        }
    }
}
