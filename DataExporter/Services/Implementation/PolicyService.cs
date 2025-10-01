using AutoMapper;
using DataExporter.Dtos;
using DataExporter.Model;
using DataExporter.Services.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace DataExporter.Services.Implementation
{
    public class PolicyService : IPolicyService
    {
        private ExporterDbContext _dbContext;
        //Added automapper lib to map entities and DTOs
        private readonly IMapper _mapper;

        public PolicyService(ExporterDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _dbContext.Database.EnsureCreated();
        }

        /// <summary>
        /// Creates a new policy from the DTO.
        /// </summary>
        /// <param name="policy"></param>
        /// <returns>Returns a ReadPolicyDto representing the new policy, if succeded. Returns null, otherwise.</returns>
        public async Task<ReadPolicyDto?> CreatePolicyAsync(CreatePolicyDto createPolicyDto)
        {
            //Added implementation
            var newPolicy = _mapper.Map<Policy>(createPolicyDto);

            await _dbContext.Policies.AddAsync(newPolicy);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<ReadPolicyDto>(newPolicy);
        }

        /// <summary>
        /// Retrives all policies.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Returns a list of ReadPoliciesDto.</returns>
        public async Task<IList<ReadPolicyDto>> ReadPoliciesAsync()
        {
            //Added implementation
            var policies = await _dbContext.Policies.ToListAsync();
            return _mapper.Map<List<ReadPolicyDto>>(policies);
        }

        /// <summary>
        /// Retrieves a policy by id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Returns a ReadPolicyDto.</returns>
        public async Task<ReadPolicyDto?> ReadPolicyAsync(int id)
        {
            //SingleAsync would throw an exception if no matching records found -> replaced with FirstOrDefault
            var policy = await _dbContext.Policies
                .FirstOrDefaultAsync(x => x.Id == id);

            return policy == null ? null : _mapper.Map<ReadPolicyDto>(policy);
        }

        /// <summary>
        /// Retrieves all policies between a date range.
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns>Returns a List of ExportDto.</returns>
        public async Task<List<ExportDto>> ExportPoliciesAsync(DateTime startDate, DateTime endDate)
        {
            //Added new method
            var policies = await _dbContext.Policies
                .Where(p => p.StartDate >= startDate && p.StartDate <= endDate)
                .Include(p => p.Notes)
                .ToListAsync();

            return _mapper.Map<List<ExportDto>>(policies);
        }
    }
}