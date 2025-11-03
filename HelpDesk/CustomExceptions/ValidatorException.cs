using FluentValidation.Results;
using System;
using System.Collections.Generic;

namespace HelpDesk.CustomExceptions
{
    public class ValidatorException : Exception
    {

        public string _errorMessage = string.Empty;
        private List<string> errores = new List<string>();

        public ValidatorException(ValidationResult errorMessage)
        {
            foreach (var error in errorMessage.Errors)
            {
                errores.Add(error.ToString());
            }
            _errorMessage = String.Join(", ", errores);
        }

        public object ErrorMessage { get; internal set; }
    }
}