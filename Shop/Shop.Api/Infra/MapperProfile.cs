using AutoMapper;
using Shop.Api.ViewModel;
using Shop.Application.User.AddAddress;
using Shop.Application.User.ChangePassword;
using Shop.Application.User.EditAddress;
using Shop.Query.User.Adress.DTOs;

namespace Shop.Api.Infra
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<AddAddressCommand, AddAdressViewModel>()
                .ForMember(f => f.PhoneNumber, r => r.MapFrom(w => w.PhoneNumber)).ReverseMap();

            
            CreateMap<ChangePasswordViewModel, ChangePasswordCommand>().ReverseMap();

            CreateMap<AdressDto, EditAdressViewModel>().ReverseMap();
            CreateMap<EditAddressCommand, AdressDto>().ReverseMap();


        }
    }
}
