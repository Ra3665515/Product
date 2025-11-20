namespace Talabat.Api.Errors
{
    public class ApiServerErrorResponse : ApiErrorResponse
    {
        public string? Details { get; set; }

        public ApiServerErrorResponse(int StatusCode, string? Message = null, string? Details = null)
            : base(StatusCode, Message)
        {
            this.Details = Details;
        }
    }

}
