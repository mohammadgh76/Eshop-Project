using MediatR;

namespace Common.Query
{
    public interface IBaseQueryHandler<TQuery, TRespons> : IRequestHandler<TQuery, TRespons>
        where TRespons : class
        where TQuery : IBaseQuery<TRespons>
    {
    }
}
