using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_P2026.Data.MetaDataApp
{
	public static class Router
	{
		public const string root = "Api";
		public const string version = "V1";
		public const string Rule = root + "/" + version + "/";

		public static class Auth
		{
			public const string prefix = Rule + "Auth/";
			public const string Register = prefix + "Register";
			public const string Login = prefix + "Login";
			public const string Logout = prefix + "Logout";
			public const string ConfirmEmail = prefix + "Confirm-Email";
			public const string ResendConfirmEmail = prefix + "Resend-Confirm-Email";
			public const string ForgotPassword = prefix + "Forgot-Password";
			public const string VerifyOtp = prefix + "Verify-Otp";
			public const string ResetPassword = prefix + "Reset-Password";
			public const string RefreshToken = prefix + "Refresh-Token";
			public const string checkEmailExists = prefix + "Check-Email/{email}";
			public const string checkUsernameExists = prefix + "Check-Username/{username}";
			public const string checkEmailVerified = prefix + "Check-Email-Verified/{email}";
		}

		public static class Users
		{
			public const string prefix = Rule + "Users/";

			public const string GetAllUsers = prefix + "all-users";
			public const string GetUserById = prefix + "Get-UserById/{id}";
			public const string UpdateUser = prefix + "Update-User";
			public const string DeleteUser = prefix + "Delete-User/{id}";
			public const string UpdateDeviceToken = prefix + "Device-Token";
		}

		public static class Tracks
		{
			public const string prefix = Rule + "Tracks/";

			public const string GetAll=prefix+"GetAll";
			public const string GetById= prefix+"GetById/{id}";
			public const string GetMentors= prefix+"GetMentors/{id}";
			public const string Create= prefix+"Create";
			public const string Update= prefix+"Update/{id}";
			public const string Delete= prefix+"Delete/{id}";
			public const string AddMentor= prefix+"AddMentor/{trackId}/mentors/{mentorId}";
			public const string RemoveMentor= prefix+"RemoveMentor/{trackId}/mentors/{mentorId}";
		}

		public static class Sessions
		{
			public const string prefix = Rule + "Sessions/";

			public const string GetAll             = prefix + "GetAll";
			public const string GetById            = prefix + "GetById/{id}";
			public const string GetMentorSessions  = prefix + "Mentor/{mentorId}";
			public const string GetStudentSessions = prefix + "Student/MySessions";
			public const string Create             = prefix + "Create";
			public const string Update             = prefix + "Update/{id}";
			public const string Accept             = prefix + "Accept/{id}";
			public const string Reject             = prefix + "Reject/{id}";
			public const string Complete           = prefix + "Complete/{id}";
			public const string Cancel             = prefix + "Cancel/{id}";
		}

		public static class Reviews
		{
			public const string prefix = Rule + "Reviews/";

			public const string GetMentorReviews     = prefix + "Mentor/{mentorId}";
			public const string GetMentorRatingStats = prefix + "Mentor/{mentorId}/Stats";
			public const string GetById              = prefix + "GetById/{id}";
			public const string GetMyReviews         = prefix + "GetMyReviews";
			public const string Create               = prefix + "Create";
			public const string Update               = prefix + "Update/{id}";
			public const string Delete               = prefix + "Delete/{id}";
		}

		public static class Chat
		{
			public const string prefix = Rule + "Chat/";

			public const string GetConversations        = prefix + "Conversations";
			public const string CreateConversation      = prefix + "Conversations";
			public const string GetMessages             = prefix + "Conversations/{conversationId}/Messages";
			public const string GetMessagesAfter        = prefix + "Conversations/{conversationId}/Messages/After/{afterMessageId}";
			public const string SendMessage             = prefix + "Conversations/{conversationId}/Messages";
			public const string MarkAsRead              = prefix + "Conversations/{conversationId}/Read";
			public const string GetUnreadCount          = prefix + "Unread-Count";
		}

		public static class Notifications
		{
			public const string prefix = Rule + "Notifications/";

			public const string GetAll         = prefix + "GetAll";
			public const string GetUnreadCount = prefix + "Unread-Count";
			public const string MarkAsRead     = prefix + "Mark-Read/{id}";
			public const string MarkAllAsRead  = prefix + "Mark-All-Read";
			public const string Delete         = prefix + "Delete/{id}";
		}
	}
}
