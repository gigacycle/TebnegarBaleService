namespace BaleService.Model
{
    public class Request
    {
        public long RequestId { get; set; }
        public long AdmitNumber { get; set; }
        public long PatientNumber { get; set; }
        public long ChatId { get; set; }
        public ContentType ContentType { get; set; }
        public RequestStatus Status { get; set; }
        public string TextMessage { get; set; }
        public RequestFile[] Files { get; set; }
    }
}
