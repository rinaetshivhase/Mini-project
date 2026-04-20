namespace SupplierApp.API.DTOs;

public record SupplierDto(int Id, string Code, string Name, string TelephoneNo, DateTime CreatedAt, DateTime? UpdatedAt);

public record CreateSupplierDto(string Code, string Name, string TelephoneNo);

public record UpdateSupplierDto(string Name, string TelephoneNo);
