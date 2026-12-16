using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CategoryService(ICaregoryRepository) : ICategoryService
{
    public Task<Response<bool>> AddCategoryAsync(CreateCategoryDto category)
    {
        throw new NotImplementedException();
    }

    public object CreateConnection()
    {
        throw new NotImplementedException();
    }

    public Task<Response<bool>> DeleteCategoryAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Response<List<CreateCategoryDto>>> GetCategoryAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Response<bool>> GetCategoryAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Response<bool>> UpdateCategoryAsync(UpdateCategoryDto category)
    {
        throw new NotImplementedException();
    }

}