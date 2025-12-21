using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.SiteEntites
{
    public class Banner : BaseEntity
    {
        public string Link { get;private set; }
        public string ImageName { get; private set; }
        public Possition possition { get; private set; }

        public Banner(string link, string imageName, Possition possition)
        {
            Guard(link, imageName);
            Link = link;
            ImageName = imageName;
            this.possition = possition;
        }

        public void Edit(string link, string imageName, Possition possition)
        {
            Guard(link, imageName);
            Link = link;
            ImageName = imageName;
            this.possition = possition;
        }

        public void Guard(string link, string imageName)
        {
            NullOrEmptyDomainDataException.CheckString(link, nameof(link));
            NullOrEmptyDomainDataException.CheckString(imageName, nameof(imageName));

        }
    }
    public enum Possition
    {
        right,
        left,
        up,
        below,
    }
}
