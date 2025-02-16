using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.SiteEntites
{
    internal class Slider : BaseEntity
    {

        public string  Title { get;private set; }
        public string ImageName { get; private set; }
        public string Link { get; private set; }
        public Slider(string title, string imageName, string link)
        {
            Guard(title, imageName, link);
            Title = title;
            ImageName = imageName;
            Link = link;
        }

        public void Edit(string title, string imageName, string link)
        {
            Guard(title, imageName, link);
            Title = title;
            ImageName = imageName;
            Link = link;
        }

        public void Guard(string title ,string link, string imageName)
        {
            NullOrEmptyDomainDataException.CheckString(title, nameof(title));
            NullOrEmptyDomainDataException.CheckString(link, nameof(link));
            NullOrEmptyDomainDataException.CheckString(imageName, nameof(imageName));

        }
    }
}
