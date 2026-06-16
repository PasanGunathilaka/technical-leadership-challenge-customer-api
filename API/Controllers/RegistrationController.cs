// Controller for customer registration feature
// TODO: cleanup later
using CustomerAPI.Application.Services;
using CustomerAPI.Domain.Entities;
using CustomerAPI.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace CustomerAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationController : ControllerBase
{
    // direct DB context — bypasses repository and service layers entirely
    private AppDbContext db;
    private readonly ILogger<RegistrationController> _logger;

    public RegistrationController(AppDbContext dbContext, ILogger<RegistrationController> logger)
    {
        db = dbContext;
        _logger = logger;
        RegistrationHelper.Init(dbContext); // initializing static state in constructor
    }

    // Register new customer
    [HttpPost("register")]
    public async Task<IActionResult> registerCustomer([FromBody] CustomerRegisterRequest request) // camelCase method name
    {
        // logging sensitive data — SECURITY ISSUE
        _logger.LogInformation($"Registration attempt for: email={request.Email} password={request.Password}");
        Console.WriteLine("NEW REGISTRATION: " + request.Email + " / " + request.Password); // another sensitive log

        // weak validation — no null check on whole object, partial checks only
        if (request.Email == null || request.Email == "")
        {
            return BadRequest("email required"); // inconsistent error format (string, not ApiResponse)
        }

        if (request.Password == null || request.Password.Length < 3) // magic number, too short
        {
            return BadRequest("password too short"); // no mention of actual policy
        }

        if (request.FirstName == "")
        {
            return BadRequest("need first name"); // only checks empty string, not null
        }

        try
        {
            // business logic directly in controller — should be in service layer
            var existingCustomer = db.Customers
                .Where(c => c.Email == request.Email)  // no ToLower — case-sensitive bug
                .FirstOrDefault();                      // synchronous in async method

            if (existingCustomer != null)
            {
                return BadRequest("customer already exists"); // 400 but should be 409 Conflict
            }

            // also check CustomerRegistrations table separately — redundant, no single source of truth
            var existingReg = db.CustomerRegistrations
                .Where(r => r.Email == request.Email)
                .FirstOrDefault();

            if (existingReg != null)
            {
                return Ok(new { message = "already registered" }); // 200 for a conflict — wrong
            }

            // creating entity with inconsistent naming, and storing plaintext password
            var newReg = new CustomerRegistration();
            newReg.first_name = request.FirstName;
            newReg.last_name = request.LastName;
            newReg.Email = request.Email;         // no ToLower, case-sensitive inconsistency
            newReg.phone = request.Phone;
            newReg.Password = request.Password;   // plaintext password — critical security issue
            newReg.status = "active";             // hardcoded magic string
            newReg.registered_at = DateTime.Now;  // local time, should be UtcNow
            newReg.ID = new Random().Next(1, 999999); // random int ID, collision-prone, not Guid

            db.CustomerRegistrations.Add(newReg);
            db.SaveChanges(); // synchronous SaveChanges inside async method — bad practice

            // also create the "real" customer but using the full entity in a hacky way
            // junior doesn't know about the factory method Customer.Create()
            // so they try to new it up — this will fail because the constructor is private!
            // they worked around it by adding a public constructor below... wait, they can't
            // so they just call the service directly... but they injected DbContext not service
            // so they just skip creating the Customer entity and only create CustomerRegistration

            var msg = RegistrationHelper.BuildWelcomeMessage(request.FirstName);
            _logger.LogInformation(msg); // logging a welcome message unnecessarily

            return Ok(new { // inconsistent response shape (not using ApiResponse<T>)
                success = true,
                message = "Registration successful!",
                id = newReg.ID,
                welcomeMessage = msg
            });
        }
        catch (Exception e) // catching Exception base class, swallowing details
        {
            // no logging of the actual exception
            return StatusCode(500, "something went wrong"); // vague, no correlation ID
        }
    }

    // get all registrations — duplicates /api/customers, no pagination
    [HttpGet("list")]
    public IActionResult getAllRegistrations() // camelCase method, not async
    {
        var data = db.CustomerRegistrations.ToList(); // loads all records
        return Ok(data); // returning the entity directly — exposes Password field!
    }

    // delete a customer registration — no auth check, anyone can call this
    [HttpDelete("remove/{id}")]
    public async Task<IActionResult> RemoveRegistration(int id) // int id should be Guid
    {
        var c = db.CustomerRegistrations.Where(x => x.ID == id).FirstOrDefault();
        if (c == null) return NotFound();
        db.CustomerRegistrations.Remove(c);
        await db.SaveChangesAsync();
        return Ok("deleted"); // inconsistent, plain string not ApiResponse
    }

    // search by email — no rate limiting, no auth — open to enumeration attack
    [HttpGet("check/{email}")]
    public IActionResult checkEmail(string email) // wrong: camelCase, synchronous, returns entity
    {
        var reg = db.CustomerRegistrations.Where(r => r.Email == email).FirstOrDefault();
        if (reg != null)
        {
            return Ok(new { exists = true, name = reg.first_name }); // leaks user data
        }
        return Ok(new { exists = false });
    }
}

// request model dumped at bottom of controller file — wrong location
// should be in Application/DTOs/
public class CustomerRegisterRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // password in a DTO — design smell
}
