global using Microsoft.EntityFrameworkCore;

global using GSTASK.Domain.Entities;
global using GSTASK.Infrastructure.Presistence.Database;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using GSTASK.Infrastructure.Repository.Base;
global using GSTASK.Infrastructure.Repository.UnitOfWork;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using System.Linq.Expressions;

global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using System.Text;
global using GSTASK.Domain.Common;
global using System.IdentityModel.Tokens.Jwt;
global using System.Security.Claims;
global using GSTASK.Domain.Options;
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.Tokens;
global using GSTASK.Application.Options;
global using MailKit.Security;
global using MimeKit;
global using GSTASK.Domain.Base.Language;
global using GSTASK.Infrastructure.Repository.Users;
global using GSTASK.Infrastructure.Services.JWT;
global using GSTASK.Domain.Enums;
global using GSTASK.Infrastructure.Services.Mail;