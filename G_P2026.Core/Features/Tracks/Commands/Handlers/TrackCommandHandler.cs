using AutoMapper;
using G_P2026.Core.Bases;
using G_P2026.Core.Features.Tracks.Commands.Models;
using G_P2026.Data.DTOs.Tracks;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Tracks.Commands.Handlers
{
    public class TrackCommandHandler : ResponseHandler,
        IRequestHandler<CreateTrackModel, Response<TrackDto>>,
        IRequestHandler<UpdateTrackModel, Response<TrackDto>>,
        IRequestHandler<DeleteTrackModel, Response<bool>>,
        IRequestHandler<AddMentorToTrackModel, Response<bool>>,
        IRequestHandler<RemoveMentorFromTrackModel, Response<bool>>
    {
        private readonly ITrackService _trackService;
        private readonly IMapper _mapper;
        private readonly ICloudinaryService _cloudinaryService;

        public TrackCommandHandler(ITrackService trackService, IMapper mapper, ICloudinaryService cloudinaryService)
        {
            _trackService = trackService;
            _mapper = mapper;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Response<TrackDto>> Handle(CreateTrackModel request, CancellationToken cancellationToken)
        {
            var dto = _mapper.Map<CreateTrackDto>(request);

            if (request.IconImage != null && request.IconImage.Length > 0)
                dto.IconUrl = await _cloudinaryService.UploadImageAsync(request.IconImage, "track-icons");

            var result = await _trackService.CreateTrackAsync(dto);
            return Created(result);
        }

        public async Task<Response<TrackDto>> Handle(UpdateTrackModel request, CancellationToken cancellationToken)
        {
            var dto = _mapper.Map<UpdateTrackDto>(request);

            if (request.IconImage != null && request.IconImage.Length > 0)
                dto.IconUrl = await _cloudinaryService.UploadImageAsync(request.IconImage, "track-icons");

            var result = await _trackService.UpdateTrackAsync(dto);
            if (result == null)
                return NotFound<TrackDto>("المسار غير موجود.");

            return Success(result);
        }

        public async Task<Response<bool>> Handle(DeleteTrackModel request, CancellationToken cancellationToken)
        {
            var deleted = await _trackService.SoftDeleteTrackAsync(request.TrackId);
            if (!deleted)
                return NotFound<bool>("المسار غير موجود.");

            return Deleted<bool>("تم إلغاء تفعيل المسار بنجاح.");
        }

        public async Task<Response<bool>> Handle(AddMentorToTrackModel request, CancellationToken cancellationToken)
        {
            var added = await _trackService.AddMentorToTrackAsync(request.TrackId, request.MentorId);
            if (!added)
                return BadRequest<bool>("المسار أو المرشد غير موجود، أو أن المرشد معين بالفعل لهذا المسار.");

            return Success(true, null);
        }

        public async Task<Response<bool>> Handle(RemoveMentorFromTrackModel request, CancellationToken cancellationToken)
        {
            var removed = await _trackService.RemoveMentorFromTrackAsync(request.TrackId, request.MentorId);
            if (!removed)
                return NotFound<bool>("تعيين المرشد غير موجود.");

            return Deleted<bool>("تم إزالة المرشد من المسار بنجاح.");
        }
    }
}
