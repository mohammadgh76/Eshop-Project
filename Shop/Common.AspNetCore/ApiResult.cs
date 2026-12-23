namespace Common.AspNetCore
{
    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public MetaData MetaData { get; set; }
    }

    public class ApiResult<TData>
    {
        public bool IsSuccess { get; set; }
        public MetaData MetaData { get; set; }
        public TData Data { get; set; }
    }
    public class MetaData
    {
        public string Message { get; set; }
        public AppStatusCode AppStatusCode { get; set; }
    }

    public enum AppStatusCode
    {
        Success = 200,
        NotFound = 404,
        BadRequest = 400,
        LogicErrore = 406,
        UnAuthorized = 402,
        ServerError = 500,

    }
}
