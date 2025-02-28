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
        public string Messeage { get; set; }
        public ApiSatusCode ApiSatusCode { get; set; }
    }

    public enum ApiSatusCode
    {
        Success = 1,
        NotFound = 2,
        BadRequest = 3,
        LogicErrore = 4,
        UnAuthorized = 5,
        ServerError = 6,

    }
}
