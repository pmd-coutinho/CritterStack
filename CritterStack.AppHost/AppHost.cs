using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgWeb();

var postgresdb = postgres.AddDatabase("marten");

var cache = builder.AddRedis("redis")
    .WithDataVolume()
    .WithRedisInsight();

var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithDataVolume(isReadOnly: false)
    .WithManagementPlugin();

var mailpit = builder.AddMailPit("mailpit");

var keycloak = builder.AddKeycloak("keycloak");

builder.AddProject<CritterStack_Api>("api")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(postgresdb)
    .WaitFor(postgresdb)
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq)
    .WithReference(mailpit)
    .WaitFor(mailpit)
    .WithReference(keycloak)
    .WaitFor(keycloak);

builder.Build().Run();