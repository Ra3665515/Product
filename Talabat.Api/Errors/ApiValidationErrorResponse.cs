namespace Talabat.Api.Errors
{
    public class ApiValidationErrorResponse : ApiErrorResponse
    {
        public IReadOnlyList<string> Errors { get; set; }

        public ApiValidationErrorResponse(IReadOnlyList<string> errors) : base(400)
        {
            this.Errors = errors;
        }
    }

}
