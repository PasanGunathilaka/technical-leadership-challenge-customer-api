// This entity tracks customer registrations
// Created by: junior dev

namespace CustomerAPI.Domain.Entities;

// I put this here because other entities are here
public class CustomerRegistration
{
    public int ID { get; set; }              // should be Guid, also inconsistent name casing
    public string first_name { get; set; }   // snake_case — inconsistent with rest of codebase
    public string last_name { get; set; }
    public string Email { get; set; }        // mixed naming style
    public string phone { get; set; }
    public string Password { get; set; }     // plaintext password stored on entity — security issue
    public string status { get; set; }       // magic string "active"/"inactive" — should be enum
    public DateTime registered_at { get; set; }

    // TODO: add address later maybe
}
