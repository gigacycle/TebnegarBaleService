namespace BaleService.Model
{
    public class BarsaAuthAjax
    {
        public bool succeed { get; set; }
        public AuthenticationData data { get; set; }
        public BarsaAjaxError error { get; set; }
    }
}
