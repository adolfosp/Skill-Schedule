IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<ParameterResource> username = builder.AddParameter("username", secret: true);
IResourceBuilder<ParameterResource> password = builder.AddParameter("password", secret: true);

IResourceBuilder<PostgresServerResource> postgres = builder.AddPostgres("postgres", userName: username, password: password)
                                                            .WithPgWeb(pgadmin => pgadmin.WithHostPort(5050));
IResourceBuilder<PostgresDatabaseResource> _ = postgres.AddDatabase("skillschedule");

IResourceBuilder<ProjectResource> resourceBuilder = builder.AddProject<Projects.Skill_Schedule_API>("skill-schedule-api")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();
