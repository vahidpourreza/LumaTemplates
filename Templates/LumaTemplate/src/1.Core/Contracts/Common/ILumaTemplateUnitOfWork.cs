using Luma.Extensions.DependencyInjection.Abstractions;

namespace LumaTemplate.Core.Contracts.Common;


public interface ILumaTemplateUnitOfWork : IUnitOfWork, IScopeLifetime
{
}
