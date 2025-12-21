using Common.Application;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Product.AddImage
{
    public class AddProductImageCommand : IBaseCommand
    {

        public IFormFile  ImageName { get;  set; }
        public long ProductId { get;  set; }
        public int Sequence { get;  set; }


    }
}
