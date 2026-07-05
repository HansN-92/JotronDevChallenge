namespace JotronDevChallenge.Models
{
    public class Certificate
    {
        public int Id { get; set; }
        public string CertificateType { get; set; } = string.Empty;
        public string CertificateNumber { get; set; } = string.Empty;
        public string NotifiedBody { get; set; } = string.Empty;
        public DateTime DateOfIssue { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
