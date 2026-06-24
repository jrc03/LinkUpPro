using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace LinkUpPro.Application.Services
{
    public class GenericService<TEntity, TDto, TKey> : IGenericService<TEntity, TDto, TKey>
    where TEntity : BaseEntity<TKey>
    where TDto : class
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<TDto>? _validator;
        private readonly IGenericRepository<TEntity, TKey> _repository;

        public GenericService(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            IValidator<TDto>? validator, 
            IGenericRepository<TEntity, TKey> repository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
            _repository = repository;
        }

        public async Task<TDto?> AddAsync(TDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);
            if (_validator is not null)
                await _validator.ValidateAndThrowAsync(dto);

            var entity = _mapper.Map<TEntity>(dto);
            await _repository.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<TDto>(entity);
        }

        public async Task<TDto?> UpdateAsync(TDto dto, TKey id)
        {
            ArgumentNullException.ThrowIfNull(dto);
            if (_validator is not null)
                await _validator.ValidateAndThrowAsync(dto);

            TEntity entity = _mapper.Map<TEntity>(dto);
            TEntity? returnEntity = await _repository.UpdateAsync(id, entity);
            if(returnEntity == null)
                return null;
            
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<TDto>(returnEntity);
        }
        public async Task<bool> DeleteAsync(TKey id)
        {
            TEntity? deletedEntity = await _repository.DeleteAsync(id);

            if(deletedEntity == null)
                return false;
            
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IReadOnlyList<TDto>> GetAllAsync()
        {
            //todo buscar otra forma de hacer esto sin ef.
            var listEntities = await _repository.GetAll().ToListAsync();
            var listEntitiesDtos = _mapper.Map<IReadOnlyList<TDto>>(listEntities);

            return listEntitiesDtos;
        }

        public async Task<TDto?> GetByIdAsync(TKey id)
        {
            TEntity? entity = await _repository.GetById(id);

            if(entity is null)
                return null;
            
            TDto dto = _mapper.Map<TDto>(entity);
            return dto;
        }
    }
}