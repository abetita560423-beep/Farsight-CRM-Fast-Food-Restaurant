namespace Farsight.domain.entities
{
    public class PromotionItem
    {
        public int PromotionItemId { get; set; }
        public int PromotionId { get; set; }
        public Promotion? Promotion { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
