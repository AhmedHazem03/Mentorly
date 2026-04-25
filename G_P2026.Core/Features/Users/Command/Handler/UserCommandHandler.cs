using G_P2026.Core.Bases;
using G_P2026.Core.Features.Users.Command.Models;
using G_P2026.Data.DTOs.Auth;
using G_P2026.Services.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using G_P2026.Infastructure.Context;
using System.Text.Json;


namespace G_P2026.Core.Features.Users.Command.Handler
{
	public class UpdateUserCommandHandler : ResponseHandler,
		IRequestHandler<UpdateUserModel, Response<UpdateUserDto>>,
		IRequestHandler<DeleteUserModel, Response<string>>,
		IRequestHandler<UpdateDeviceTokenModel, Response<bool>>
	{
		private readonly IUsersService _usersService;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IMapper _mapper;
		private readonly ICloudinaryService _cloudinaryService;

		public UpdateUserCommandHandler(IUsersService usersService, UserManager<ApplicationUser> userManager, IMapper mapper, ICloudinaryService cloudinaryService)
		{
			_usersService = usersService;
			_userManager = userManager;
			_mapper = mapper;
			_cloudinaryService = cloudinaryService;
		}

		public async Task<Response<UpdateUserDto>> Handle(UpdateUserModel request, CancellationToken cancellationToken)
		{
			var existingUser = await _userManager.FindByIdAsync(request.UserId);
			if (existingUser == null)
				return NotFound<UpdateUserDto>("المستخدم غير موجود");

			// Map request to existing user
			_mapper.Map(request, existingUser);

			// Map new fields manually
			if (request.University != null) existingUser.University = request.University;
			if (request.Skills != null) existingUser.Skills = JsonSerializer.Serialize(request.Skills);
			if (request.IsActive.HasValue) existingUser.IsActive = request.IsActive;
			if (request.Paid.HasValue) existingUser.Paid = request.Paid;

			// Upload profile image to Cloudinary if provided
			if (request.ProfileImage != null && request.ProfileImage.Length > 0)
				existingUser.ProfileImageUrl = await _cloudinaryService.UploadImageAsync(request.ProfileImage, "profile-images");

			// Update User
			var updatedUser = await _userManager.UpdateAsync(existingUser);

			// Check if update succeeded
			if (!updatedUser.Succeeded)
				return BadRequest<UpdateUserDto>(updatedUser.Errors.Select(e => e.Description).FirstOrDefault() ?? "Failed to update user");

			// Return the updated user
			var updatedUserDTO = _mapper.Map<ApplicationUser, UpdateUserDto>(existingUser);
			return Success(updatedUserDTO);
		}

		public async Task<Response<string>> Handle(DeleteUserModel request, CancellationToken cancellationToken)
		{
			var User = await _userManager.FindByIdAsync(request.UserId);
			if (User == null) return NotFound<string>("المستخدم غير موجود");
			var result = await _userManager.DeleteAsync(User);
			if (!result.Succeeded) return BadRequest<string>(result.Errors.Select(e => e.Description).FirstOrDefault() ?? "Failed to delete user");
			return Success($"User deleted successfully With \n ID : {request.UserId} \n Name : {User.UserName}");
		}

		public async Task<Response<bool>> Handle(UpdateDeviceTokenModel request, CancellationToken cancellationToken)
		{
			var user = await _userManager.FindByIdAsync(request.UserId);
			if (user == null) return NotFound<bool>("المستخدم غير موجود");

			user.FcmDeviceToken = request.DeviceToken;
			await _userManager.UpdateAsync(user);
			return Success(true);
		}
    }
}
