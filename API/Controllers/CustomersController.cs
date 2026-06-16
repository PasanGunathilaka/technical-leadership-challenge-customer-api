using CustomerAPI.Application.Common;
using CustomerAPI.Application.DTOs;
using CustomerAPI.Application.Interfaces;
using CustomerAPI.Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CustomerAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    private readonly IValidator<CreateCustomerDto> _createValidator;
    private readonly IValidator<UpdateCustomerDto> _updateValidator;
    private readonly CustomerQueryService _queryService;

    public CustomersController(
        ICustomerService service,
        IValidator<CreateCustomerDto> createValidator,
        IValidator<UpdateCustomerDto> updateValidator,
        CustomerQueryService queryService)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _queryService = queryService;
    }

    /// <summary>Returns all active customers.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CustomerDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var customers = await _service.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CustomerDto>>.Ok(customers));
    }

    /// <summary>Returns a single customer by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CustomerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<CustomerDto>.Ok(customer));
    }

    /// <summary>Creates a new customer.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CustomerDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto, CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<CustomerDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage)));

        var customer = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = customer.Id },
            ApiResponse<CustomerDto>.Ok(customer, "Customer created successfully."));
    }

    /// <summary>Updates an existing customer.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CustomerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerDto dto, CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<CustomerDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage)));

        var customer = await _service.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<CustomerDto>.Ok(customer, "Customer updated successfully."));
    }

    /// <summary>Returns a paginated list of active customers.</summary>
    /// <param name="pageNumber">Page number (1-based).</param>
    /// <param name="pageSize">Number of items per page (max 100).</param>
    [HttpGet("paged")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CustomerDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        // MISSED EDGE CASE: no validation that pageNumber >= 1 and pageSize >= 1.
        // If pageNumber = 0, Skip((0-1)*10) = Skip(-10) throws an ArgumentOutOfRangeException.
        // If pageSize = 0, TotalPages calculation does division by zero (TotalCount / 0).
        if (pageSize > 100)
            pageSize = 100; // caps page size but doesn't guard the lower bound

        var result = await _queryService.GetPagedCustomersAsync(pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(result));
    }

    /// <summary>Deletes a customer by ID.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Customer deleted successfully."));
    }
}
