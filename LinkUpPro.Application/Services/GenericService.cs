using AutoMapper;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public abstract class GenericService : IGenericService
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IMapper _mapper;

        protected GenericService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
    }
}
