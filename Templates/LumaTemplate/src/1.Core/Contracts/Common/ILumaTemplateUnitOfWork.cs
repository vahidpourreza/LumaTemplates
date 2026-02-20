using Luma.Core.Contracts.Data.Commands;
using Luma.Extensions.DependencyInjection.Abstractions;

namespace LumaTemplate.Core.Contracts.Common;


public interface ILumaTemplateUnitOfWork : IUnitOfWork, IScopeLifetime
{
}
