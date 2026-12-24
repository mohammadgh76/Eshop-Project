using Common.Application;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Order.CheckOut
{
    public class OrderCheckOutCommandHandler : IBaseCommandHandler<OrderCheckOutCommand>
    {
        private readonly IOrderRepo orderRepo;

        public OrderCheckOutCommandHandler(IOrderRepo orderRepo)
        {
            this.orderRepo = orderRepo;
        }
        public async Task<OperationResult> Handle(OrderCheckOutCommand request, CancellationToken cancellationToken)
        {
            var currentorder = await orderRepo.GetCurrentUserOrder(request.UserId);
            if (currentorder == null)
            {
                return OperationResult.NotFound();

            }

            var address = new OrderAddress(request.Shire, request.City, request.PostalCode, request.PostalAddress, 
                request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            currentorder.Checkout(address);
            orderRepo.Update(currentorder);
            await orderRepo.Save();
            return OperationResult.Success();
        }
    }

}
