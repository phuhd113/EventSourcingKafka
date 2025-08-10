using Confluent.Kafka;
using CQRS.Core.Domain;
using CQRS.Core.Handler;
using CQRS.Core.Infrastructure;
using CQRS.Core.Producer;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using Post.Cmd.Api.Commands;
using Post.Cmd.Domain.Aggregate;
using Post.Cmd.Infrastructure.Config;
using Post.Cmd.Infrastructure.Dispatchers;
using Post.Cmd.Infrastructure.Handler;
using Post.Cmd.Infrastructure.Producers;
using Post.Cmd.Infrastructure.Repositories;
using Post.Cmd.Infrastructure.Stores;
using CQRS.Core.Events;
using Post.Common.Events;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.Configure<MongoDbConfig>(builder.Configuration.GetSection(nameof(MongoDbConfig)));
builder.Services.Configure<ProducerConfig>(builder.Configuration.GetSection(nameof(ProducerConfig)));
builder.Services.AddScoped<IEventStoreRepository, EventStoreRepostiory>();
builder.Services.AddScoped<IEventProducer, EventProducer>();
builder.Services.AddScoped<IEventStore, EventStore>();
builder.Services.AddScoped<IEventSourcingHandler<PostAggregate>, EventSourcingHandler>();
builder.Services.AddScoped<ICommandHandler, CommandHandler>();
BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));

BsonClassMap.RegisterClassMap<BaseEvent>();
BsonClassMap.RegisterClassMap<PostCreatedEvent>();
BsonClassMap.RegisterClassMap<MessageUpdatedEvent>();
BsonClassMap.RegisterClassMap<PostLikedEvent>();
BsonClassMap.RegisterClassMap<CommentAddedEvent>();
BsonClassMap.RegisterClassMap<CommentUpdatedEvent>();
BsonClassMap.RegisterClassMap<CommentRemovedEvent>();
BsonClassMap.RegisterClassMap<PostRemovedEvent>();

// Hàm để đăng ký các handler với dispatcher
var commandHandler = builder.Services.BuildServiceProvider().GetRequiredService<ICommandHandler>();
var displatcher = new CommandDispatcher();
displatcher.RegisterHandler<NewPostCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<EditMessageCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<LikePostCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<AddCommentCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<EditCommentCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<RemoveCommentCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<DeletePostCommand>(commandHandler.HandleAsyc);
displatcher.RegisterHandler<RestoreReadDbCommand>(commandHandler.HandleAsyc);
builder.Services.AddSingleton<ICommandDispatcher>(_ => displatcher);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseAuthentication();

app.MapControllers();

app.Run();
