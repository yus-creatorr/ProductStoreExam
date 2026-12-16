using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

    public interface ICategoryService
    {
     Task<Response<bool>> AddCategoryAsync(CreateCategoryDto category);
        Task<Response<bool>> DeleteCategoryAsync(int id);
        Task<Response<bool>> UpdateCategoryAsync(UpdateCategoryDto category);
        Task<Response<List<CreateCategoryDto>>> GetCategoryAsync(int id);
        Task<Response<bool>> GetCategoryAsync();
    object CreateConnection();
}

