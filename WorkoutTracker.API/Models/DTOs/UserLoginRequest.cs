namespace WorkoutTracker.API.Models.DTOs
{
    public class UserLoginRequest
    {
        /// <summary>
        /// The user's registered email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The user's login password.
        /// </summary>
        public string Password { get; set; }
    }
}
