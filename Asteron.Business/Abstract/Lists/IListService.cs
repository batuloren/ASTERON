using Asteron.Shared.DTOs.Lists;
using Asteron.Shared.Models.Lists;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.Shared.Results;


namespace Asteron.Business.Abstract.Lists
{
    public interface IListService 
    {
        Task<DataResult<List<ListDetailDTO>>> GetList();

        Task<DataResult<List<GetListsByBoardIdResponse>>> GetListByBoardId(GetListsByBoardIdRequest req);

        Task<DataResult<GetListByIdResponse>> GetById(GetListByIdRequest req);

        Task<DataResult<ListCreateResponseDTO>> Add(ListCreateDTO req);

        Task<DataResult<ListUpdateResponseDTO>> Update(ListUpdateDTO req, GetListByIdRequest id);

        Task<DataResult<Guid>> Delete(GetListByIdRequest id);

        Task<DataResult<Guid>> ArchiveAsync(GetListByIdRequest req);

    }
}
