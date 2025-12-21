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
        Success = 1,
        NotFound = 2,
        BadRequest = 3,
        LogicErrore = 4,
        UnAuthorized = 5,
        ServerError = 6,

    }
}
