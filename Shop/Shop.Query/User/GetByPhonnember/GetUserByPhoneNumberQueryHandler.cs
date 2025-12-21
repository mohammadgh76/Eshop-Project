using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.User.DTOs;

namespace Shop.Query.User.GetByPhonnember
{
    public class GetUserByPhoneNumberQueryHandler : IBaseQueryHandler<GetUserByPhoneNumberQuery, UserDTO>
    {
        private readonly ShopContext _context;

        public GetUserByPhoneNumberQueryHandler(ShopContext context)
        {
            _context = context;
        }
        public async Task<UserDTO> Handle(GetUserByPhoneNumberQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(s=> s.PhoneNumber.Contains(request.PhoneNumber));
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
