using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.User.DTOs;

namespace Shop.Query.User.GetById
{
    public class GetUserByIdQueryHanlder : IBaseQueryHandler<GetUserByIdQuery, UserDTO>
    {
        private readonly ShopContext _context;

        public GetUserByIdQueryHanlder(ShopContext context)
        {
            _context = context;
        }

        public async Task<UserDTO> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(r=> r.Id == request.UserId, cancellationToken);
            if (user == null)
            {
                return null;
            }

            var model = user.MapUserToUserDTO();
            model.SetRolesTilte(_context);
            return model;

        }
    }
}
