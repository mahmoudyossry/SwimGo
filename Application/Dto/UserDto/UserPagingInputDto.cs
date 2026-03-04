using SwimGo.Core.IDto;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Application.Dto
{
    public class UserPagingInputDto : PagingInputDto, IUserPagingInputDto
    {
        public int? clubId { get; set; }
        public int? TypeId { get; set; }
    }
}
