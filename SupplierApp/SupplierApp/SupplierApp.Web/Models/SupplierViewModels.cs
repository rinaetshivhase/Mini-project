using System.ComponentModel.DataAnnotations;

namespace SupplierApp.Web.Models;

public class SupplierViewModel
{
    public int     Id          { get; set; }
    public string  Code        { get; set; } = string.Empty;
    public string  Name        { get; set; } = string.Empty;
    public string  TelephoneNo { get; set; } = string.Empty;
    public DateTime CreatedAt  { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class AddSupplierViewModel
{
    [Required(ErrorMessage = "Supplier code is required.")]
    [MaxLength(10, ErrorMessage = "Code may not exceed 10 characters.")]
    [Display(Name = "Supplier Code")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Company name is required.")]
    [MaxLength(200)]
    [Display(Name = "Company Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telephone number is required.")]
    [MaxLength(20)]
    [RegularExpression(@"^\d[\d\s\-]{6,19}$", ErrorMessage = "Enter a valid telephone number.")]
    [Display(Name = "Telephone No")]
    public string TelephoneNo { get; set; } = string.Empty;
}

public class SearchViewModel
{
    [Display(Name = "Company Name")]
    public string? SearchTerm { get; set; }

    public IEnumerable<SupplierViewModel> Results { get; set; } = Enumerable.Empty<SupplierViewModel>();

    public bool HasSearched { get; set; }
}
