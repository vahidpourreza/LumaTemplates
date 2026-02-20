using Luma.Extensions.MessageBus.Abstractions;
using Luma.Extensions.MessageBus.Abstractions.Fakes;

namespace LumaTemplate.Endpoints.API.Extensions;

public static class HostingExtensions
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;


        #region Extensions_Utilities
        builder.Services.AddLumaApiCore("Luma", "LumaTemplate");
        builder.Services.AddLumaObservabilitySupport(configuration, "OpenTelemetry");
        builder.Services.AddLumaDefaultApiVersioning();
        builder.Services.AddLumaSqlDistributedCache(configuration, "Cache");
        builder.Services.AddLumaNewtonSoftSerializer();
        builder.Services.AddLumaWebUserInfoService(configuration, "WebUserInfo", false);
        builder.Services.AddLumaParrotTranslator(configuration, "ParrotTranslator");
        builder.Services.AddLumaScalar(configuration, "Scalar");
        builder.Services.AddLumaAutoMapperProfiles(configuration, "AutoMapper");
        builder.Services.AddSoftwarePartDetector(configuration, "SoftwarePart");
        builder.Services.AddLumaBasicHealthChecks(configuration);
        builder.Services.AddNonValidatingValidator();
        #endregion

        #region Authentication_Authorization
        builder.Services.AddLumaApiAuthentication(configuration, "ApiAuthentication");
        builder.Services.AddLumaApiAuthorization(configuration, "ApiAuthorization");
        #endregion

        #region DbContext

        builder.Services.AddDbContext<DbContextNameCommandDbContext>(c =>
                        c.UseSqlServer(configuration.GetConnectionString("CommandDb_ConnectionString"))
                       .AddInterceptors(new SetPersianYeKeInterceptor(), new AddAuditDataInterceptor())
                       .AddInterceptors(new AddChangeDataLogInterceptor()));

        builder.Services.AddDbContext<DbContextNameQueryDbContext>(c => c.UseSqlServer(configuration.GetConnectionString("QueryDb_ConnectionString")));


        #endregion

        #region Messaging

        //builder.Services.AddLumaPollingPublisherDalSql(configuration, "PollingPublisherSqlStore");
        //builder.Services.AddLumaPollingPublisher(configuration, "PollingPublisher");

        //builder.Services.AddLumaMessageInboxDalSql(configuration, "MessageInboxSqlStore");
        //builder.Services.AddLumaMessageInbox(configuration, "MessageInbox");

        //builder.Services.AddLumaRabbitMqMessageBus(configuration, "RabbitMq");

        builder.Services.AddScoped<IMessageConsumer, FakeMessageConsumer>();
        builder.Services.AddScoped<ISendMessageBus, FakeSendMessageBus>();
        builder.Services.AddScoped<IReceiveMessageBus, FakeReceiveMessageBus>();

        #endregion

        #region ChangeData

        builder.Services.AddLumaChangeDatalogDalSql(c =>
        {
            c.ConnectionString = configuration.GetConnectionString("CommandDb_ConnectionString");
        });

        builder.Services.AddLumaHamsterChangeDatalog(c =>
        {
            c.BusinessIdFieldName = "BusinessId";
        });

        #endregion


       //builder.Services.AddDiscoveryClient();

        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {

        app.UseLumaObservabilityMiddlewares();
        app.UseLumaScalar();
        app.UseLumaApiExceptionHandler();
        app.UseSerilogRequestLogging();
        app.UseStatusCodePages();

        #region UseCors

        app.UseCors(delegate (CorsPolicyBuilder builder)
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyHeader();
            builder.AllowAnyMethod();
        });

        #endregion


        app.UseHttpsRedirection();


        #region Receive Events/Commands

        //  app.Services.ReceiveEventFromRabbitMqMessageBus(new KeyValuePair<string, string>("LumaTemplate", "UserMobileChanged"));
        //  app.Services.ReceiveCommandFromRabbitMqMessageBus("PersonCommand");

        #endregion

        app.MapHealthEnpoints();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers().RequireAuthorization();

        // app.Services.GetService<SoftwarePartDetectorService>()?.Run();


        return app;
    }
}