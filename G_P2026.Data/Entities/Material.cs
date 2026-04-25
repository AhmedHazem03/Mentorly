using System;
using System.Collections.Generic;

namespace G_P2026.Data.Entities
{
    public class Material
    {
        public int MaterialId { get; set; }

        // FK → AspNetUsers.Id  (uploader)
        public string UserId { get; set; } = null!;

        // Optional – which track this material belongs to
        public int? TrackId { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Subject { get; set; }

        // Academic year: 1 / 2 / 3 / 4
        public int? Year { get; set; }

        // PDF / Video / Link / Code
        public string? MaterialType { get; set; }

        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
        public long? FileSizeKb { get; set; }

        public int DownloadCount { get; set; } = 0;
        public DateTime UploadedAt { get; set; }

        public Track? Track { get; set; }
        public ICollection<Download> Downloads { get; set; } = new List<Download>();
    }
}
