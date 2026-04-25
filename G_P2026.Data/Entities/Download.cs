using System;

namespace G_P2026.Data.Entities
{
    public class Download
    {
        public int DownloadId { get; set; }
        public int MaterialId { get; set; }

        // FK → AspNetUsers.Id
        public string UserId { get; set; } = null!;

        public DateTime DownloadedAt { get; set; }
        public string? DeviceInfo { get; set; }

        public Material Material { get; set; } = null!;
    }
}
