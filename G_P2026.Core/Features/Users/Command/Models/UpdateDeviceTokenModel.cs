using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Users.Command.Models
{
    public class UpdateDeviceTokenModel : IRequest<Response<bool>>
    {
        public string DeviceToken { get; set; } = null!;
        /// <summary>Set by the Controller from JWT claims.</summary>
        public string UserId { get; set; } = null!;
    }
}
