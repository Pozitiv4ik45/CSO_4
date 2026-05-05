using TeaWebApi.Models;

namespace TeaWebApi.Services;

public interface ITeaService
{
    Task<List<Tea>> GetAllTeasAsync();
}