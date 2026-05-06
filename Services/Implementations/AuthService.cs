using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.AspNetCore.Identity;
using week1.Data.DB;
using week1.DTOS.Request;
using week1.DTOS.Response;
using week1.Entities;
using week1.Services.Interfaces;

namespace week1.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<User> signInManager;
        private readonly UserManager<User> userManager;
        private readonly JWTTokenService jwtTokenService;

        public AuthService(SignInManager<User> signInManager, UserManager<User> userManager, JWTTokenService jwtTokenService, AppDBContext context)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.jwtTokenService = jwtTokenService;
        }

        public async Task<RegisterResponse> RegisterStudent(RegisterStudentDto registerStudentDto)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var user = new User
                {
                    UserName = registerStudentDto.Email.Split('@')[0],
                    Email = registerStudentDto.Email,
                    FirstName = registerStudentDto.FirstName,
                    LastName = registerStudentDto.LastName,
                    PhoneNumber = registerStudentDto.Phone
                };

                var result = await userManager.CreateAsync(user, registerStudentDto.Password);
                if (!result.Succeeded)
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        Message = result.ToString()
                    };
                }

                await userManager.AddToRoleAsync(user, "Student");

                scope.Complete(); 

                return new RegisterResponse
                {
                    Success = true,
                    Message = "Registration successful"
                };
            } 
        }

        public async Task<LoginResponse> LoginAsync(LoginDTOs loginDTOs)
        {
            User? user = await userManager.FindByEmailAsync(loginDTOs.Email);
            if (user == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }
            else
            {
                var signInResult = await signInManager.CheckPasswordSignInAsync(user, loginDTOs.Password, false);
                if (signInResult.Succeeded)
                {
                    return new LoginResponse
                    {
                        Success = true,
                        Message = "Login successful",
                        Token = jwtTokenService.GenerateToken()
                    };
                }
                else
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid email or password"
                    };
                }
            }
        }
    }
}