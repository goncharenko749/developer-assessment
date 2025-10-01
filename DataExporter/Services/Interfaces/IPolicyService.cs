using DataExporter.Dtos;

namespace DataExporter.Services.Interfaces
{
    public interface IPolicyService
    {
        Task<ReadPolicyDto?> CreatePolicyAsync(CreatePolicyDto createPolicyDto);
        Task<IList<ReadPolicyDto>> ReadPoliciesAsync();
        Task<ReadPolicyDto?> ReadPolicyAsync(int id);
        Task<List<ExportDto>> ExportPoliciesAsync(DateTime startDate, DateTime endDate);
    }
}
