namespace Domain.Entities;

public class FaqCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<Faq> FAQs { get; set; } = new List<Faq>();
}