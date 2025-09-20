


namespace GSTASK.Application.Features.Users.Commands.SignUp;

public record UserSignUpRequest(string email , 
                                string username , 
                                bool gender , 
                                int age , 
                                LanguagePropertyDto langProperty,
                                string password ):IRequest<Result>;
