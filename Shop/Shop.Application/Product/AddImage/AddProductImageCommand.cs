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
        public AddProductImageCommand(IFormFile imageName, long productId, int sequence)
        {
            ImageName = imageName;
            ProductId = productId;
            Sequence = sequence;
        }

        public IFormFile  ImageName { get; private set; }
        public long ProductId { get; private set; }
        public int Sequence { get; private set; }


    }
}
