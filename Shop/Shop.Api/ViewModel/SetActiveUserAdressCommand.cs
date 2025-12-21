namespace Shop.Api.ViewModel
{
    public class SetActiveUserAdressCommand
    {
        public SetActiveUserAdressCommand(long userId, long adressId)
        {
            UserId = userId;
            this.adressId = adressId;
        }

        public long UserId { get;private set; }
        public long adressId { get;private set; }

    }
}
