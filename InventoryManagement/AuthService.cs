namespace InventoryManagement
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }

        public static AuthResult Ok(User user, string message)
        {
            return new AuthResult { Success = true, User = user, Message = message };
        }

        public static AuthResult Fail(string message)
        {
            return new AuthResult { Success = false, Message = message };
        }
    }

    public class AuthService
    {
        private readonly UserRepository userRepository;

        public AuthService()
        {
            userRepository = new UserRepository();
        }

        public void Initialize()
        {
            userRepository.EnsureUsersTableExists();
        }

        public AuthResult Register(string fullName, string username, string password, string role = "Staff")
        {
            userRepository.EnsureUsersTableExists();

            if (userRepository.UsernameExists(username))
            {
                return AuthResult.Fail("This username is already taken. Please choose another one.");
            }

            string hashedPassword = PasswordHasher.HashPassword(password);

            User newUser = new User
            {
                FullName = fullName.Trim(),
                Username = username.Trim(),
                PasswordHash = hashedPassword,
                Role = string.IsNullOrWhiteSpace(role) ? "Staff" : role.Trim()
            };

            int rows = userRepository.Insert(newUser);
            if (rows > 0)
            {
                return AuthResult.Ok(newUser, "Account created successfully! You can now sign in.");
            }

            return AuthResult.Fail("Could not create account. Please try again.");
        }

        public AuthResult Login(string username, string password)
        {
            userRepository.EnsureUsersTableExists();

            User user = userRepository.GetByUsername(username);
            if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                return AuthResult.Fail("Invalid username or password.");
            }

            return AuthResult.Ok(user, "Sign-in successful!");
        }
    }
}
