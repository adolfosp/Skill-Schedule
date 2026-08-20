IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<ParameterResource> username = builder.AddParameter("username", secret: true);
IResourceBuilder<ParameterResource> password = builder.AddParameter("password", secret: true);

IResourceBuilder<PostgresServerResource> postgres = builder.AddPostgres("postgres", userName: username, password: password)
                                                            .WithPgWeb(pgadmin => pgadmin.WithHostPort(5050));


IResourceBuilder<PostgresDatabaseResource> database = postgres.WithDataVolume("postgres-data").AddDatabase("skillschedule");

IResourceBuilder<ProjectResource> resourceBuilder = builder.AddProject<Projects.SkillScheduleAPI>("skill-schedule-api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
