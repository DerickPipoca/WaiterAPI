namespace WaiterAPI.Exceptions
{
    public class ErrorOnValidationException : WaiterAPIException
    {
        public IList<string> ErrorMessages { get; set; }
        public ErrorOnValidationException(IList<string> errorMessages) => ErrorMessages = errorMessages;
    }
}