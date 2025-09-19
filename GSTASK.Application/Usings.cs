global using MediatR;
global using GSTASK.Infrastructure.Repository.UnitOfWork;
global using GSTASK.Domain.Common;

global using GSTASK.Domain.Enums;

global using GSTASK.Domain.Entities;
global using Microsoft.EntityFrameworkCore;
global using GSTASK.Application.Features.Articles.DTOs;
global using GSTASK.Application.Features.Users.DTOs;
global using GSTASK.Application.Features.Comments.DTOs;
global using Microsoft.Extensions.DependencyInjection;

global using GSTASK.Infrastructure.Services.Filter;

global using GSTASK.Infrastructure.Repository.Users;
global using GSTASK.Infrastructure.Services.Mail;
global using GSTASK.Infrastructure.Services.JWT;
global using Microsoft.IdentityModel.Tokens;
global using System.IdentityModel.Tokens.Jwt;
global using Microsoft.AspNetCore.Identity;
global using GSTASK.Application.Features.Users.Commands.SignUp;
global using GSTASK.Application.Options;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.Extensions.Configuration;
global using System.Text;