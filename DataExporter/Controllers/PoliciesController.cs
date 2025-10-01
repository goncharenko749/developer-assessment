using DataExporter.Dtos;
using DataExporter.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DataExporter.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PoliciesController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public PoliciesController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpPost]
        public async Task<IActionResult> PostPolicies([FromBody] CreatePolicyDto createPolicyDto)
        {
            //Added implementation
            var createdPolicy = await _policyService.CreatePolicyAsync(createPolicyDto);

            return CreatedAtAction(nameof(GetPolicy), new { policyId = createdPolicy.Id }, createdPolicy);
        }


        [HttpGet]
        public async Task<IActionResult> GetPolicies()
        {
            //Added implementation
            var policies = await _policyService.ReadPoliciesAsync();

            if (!policies.Any())
            {
                return NoContent();
            }

            return Ok(policies);
        }

        [HttpGet("{policyId}")]
        public async Task<IActionResult> GetPolicy([FromRoute] int policyId)
        {
            //Added Null check, awaiting and FromRoute for better readability
            var policy = await _policyService.ReadPolicyAsync(policyId);

            if (policy == null)
            {
                return NotFound($"Policy with ID {policyId} not found.");
            }

            return Ok(policy);
        }


        [HttpPost("export")]
        public async Task<IActionResult> ExportData([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            //Added implementation
            if (startDate > endDate)
            {
                return BadRequest("Start date must be before end date.");
            }

            var exportData = await _policyService.ExportPoliciesAsync(startDate, endDate);

            if (!exportData.Any())
            {
                return NoContent();
            }

            return Ok(exportData);
        }
    }
}