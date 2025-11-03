using System;


namespace HelpDesk.CustomExceptions
{
    public class CustomException : Exception
    {
        public string _errorMessage = string.Empty;

        public CustomException(string errorMessage)
        {
            _errorMessage = errorMessage;
        }
    }
}