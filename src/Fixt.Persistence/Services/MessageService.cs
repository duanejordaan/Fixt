using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Fixt.Persistence;

namespace Fixt.Persistence.Services;

public class MessageService : IMessageService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IClientProfileRepository _clientProfileRepository;
    private readonly ITradieProfileRepository _tradieProfileRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeService _dateTimeService;
    private readonly FixtDbContext _dbContext;

    public MessageService(
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository,
        IJobRepository jobRepository,
        IClientProfileRepository clientProfileRepository,
        ITradieProfileRepository tradieProfileRepository,
        IUserRepository userRepository,
        INotificationService notificationService,
        IDateTimeService dateTimeService,
        FixtDbContext dbContext)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _jobRepository = jobRepository;
        _clientProfileRepository = clientProfileRepository;
        _tradieProfileRepository = tradieProfileRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _dateTimeService = dateTimeService;
        _dbContext = dbContext;
    }

    public async Task<Result<IReadOnlyList<ConversationSummaryDto>>> GetUserConversationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var conversations = await _conversationRepository.GetByUserIdAsync(userId, cancellationToken);

        var summaries = new List<ConversationSummaryDto>();
        foreach (var conv in conversations)
        {
            var unreadCount = await _conversationRepository.GetUnreadCountForUserAsync(conv.Id, userId, cancellationToken);
            var lastMessage = await _messageRepository.GetLatestByConversationIdAsync(conv.Id, cancellationToken);
            
            var isClient = conv.ClientUserId == userId;
            var otherPartyName = isClient 
                ? conv.TradieUser.FullName 
                : conv.ClientUser.FullName;

            summaries.Add(new ConversationSummaryDto(
                conv.Id,
                conv.JobId,
                conv.Job.Title,
                otherPartyName,
                conv.LastMessageAt,
                unreadCount,
                lastMessage?.Content.Length > 50 
                    ? lastMessage.Content[..50] + "..." 
                    : lastMessage?.Content));
        }

        return Result.Success<IReadOnlyList<ConversationSummaryDto>>(summaries);
    }

    public async Task<Result<ConversationDto>> GetConversationAsync(
        Guid userId,
        Guid conversationId,
        CancellationToken cancellationToken = default)
    {
        var conversation = await _conversationRepository.GetWithMessagesAsync(conversationId, cancellationToken: cancellationToken);
        if (conversation == null)
            return Result.Failure<ConversationDto>("Conversation not found.");

        // Verify user is a participant
        if (conversation.ClientUserId != userId && conversation.TradieUserId != userId)
            return Result.Failure<ConversationDto>("You are not a participant in this conversation.");

        var unreadCount = await _conversationRepository.GetUnreadCountForUserAsync(conversationId, userId, cancellationToken);
        var lastMessage = conversation.Messages.LastOrDefault();

        return Result.Success(MapToDto(conversation, unreadCount, lastMessage));
    }

    public async Task<Result<MessageDto>> SendMessageAsync(
        Guid userId,
        Guid conversationId,
        string content,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(content))
            return Result.Failure<MessageDto>("Message content cannot be empty.");

        var conversation = await _conversationRepository.GetWithMessagesAsync(conversationId, 1, cancellationToken);
        if (conversation == null)
            return Result.Failure<MessageDto>("Conversation not found.");

        // Verify user is a participant
        if (conversation.ClientUserId != userId && conversation.TradieUserId != userId)
            return Result.Failure<MessageDto>("You are not a participant in this conversation.");

        var sender = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (sender == null)
            return Result.Failure<MessageDto>("User not found.");

        var message = new Message
        {
            ConversationId = conversationId,
            SenderUserId = userId,
            Content = content,
            IsRead = false
        };

        await _messageRepository.AddAsync(message, cancellationToken);

        // Update conversation last message time
        conversation.LastMessageAt = _dateTimeService.UtcNow;
        _conversationRepository.Update(conversation);

        await _dbContext.SaveChangesAsync(cancellationToken);

        // Notify recipient
        var recipientUserId = conversation.ClientUserId == userId 
            ? conversation.TradieUserId 
            : conversation.ClientUserId;

        await _notificationService.CreateNotificationAsync(
            recipientUserId,
            NotificationType.MessageReceived,
            "New Message",
            $"You have a new message from {sender.FullName}",
            conversationId,
            "Conversation",
            cancellationToken);

        return Result.Success(MapMessageToDto(message, sender));
    }

    public async Task<Result> MarkConversationAsReadAsync(
        Guid userId,
        Guid conversationId,
        CancellationToken cancellationToken = default)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId, cancellationToken);
        if (conversation == null)
            return Result.Failure("Conversation not found.");

        // Verify user is a participant
        if (conversation.ClientUserId != userId && conversation.TradieUserId != userId)
            return Result.Failure("You are not a participant in this conversation.");

        await _messageRepository.MarkAsReadAsync(conversationId, userId, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<ConversationDto>> StartConversationAsync(
        Guid userId,
        Guid jobId,
        string initialMessage,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(initialMessage))
            return Result.Failure<ConversationDto>("Initial message cannot be empty.");

        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<ConversationDto>("Job not found.");

        // Determine if user is client or tradie
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);

        Guid clientUserId;
        Guid tradieUserId;

        if (clientProfile != null && job.ClientProfileId == clientProfile.Id)
        {
            // User is the job owner (client) - need a tradie to start conversation with
            // For now, this requires a quote to exist (tradie showed interest)
            return Result.Failure<ConversationDto>("Clients should use the quote response to start conversations.");
        }
        else if (tradieProfile != null)
        {
            // User is a tradie starting conversation about a job
            clientUserId = job.ClientProfile.UserId;
            tradieUserId = userId;
        }
        else
        {
            return Result.Failure<ConversationDto>("You must have a profile to start a conversation.");
        }

        // Check if conversation already exists
        var existingConversation = await _conversationRepository.GetByParticipantsAsync(
            jobId, clientUserId, tradieUserId, cancellationToken);

        if (existingConversation != null)
        {
            // Add message to existing conversation
            var sendResult = await SendMessageAsync(userId, existingConversation.Id, initialMessage, cancellationToken);
            if (sendResult.IsFailure)
                return Result.Failure<ConversationDto>(sendResult.Error!);

            return await GetConversationAsync(userId, existingConversation.Id, cancellationToken);
        }

        // Create new conversation
        var conversation = new Conversation
        {
            JobId = jobId,
            ClientUserId = clientUserId,
            TradieUserId = tradieUserId,
            LastMessageAt = _dateTimeService.UtcNow
        };

        await _conversationRepository.AddAsync(conversation, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Add initial message
        var sender = await _userRepository.GetByIdAsync(userId, cancellationToken);
        var message = new Message
        {
            ConversationId = conversation.Id,
            SenderUserId = userId,
            Content = initialMessage,
            IsRead = false
        };

        await _messageRepository.AddAsync(message, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Notify recipient
        await _notificationService.CreateNotificationAsync(
            clientUserId,
            NotificationType.MessageReceived,
            "New Conversation",
            $"{sender!.FullName} started a conversation about your job: {job.Title}",
            conversation.Id,
            "Conversation",
            cancellationToken);

        // Reload with full data
        return await GetConversationAsync(userId, conversation.Id, cancellationToken);
    }

    #region Mapping Helpers

    private static ConversationDto MapToDto(Conversation conv, int unreadCount, Message? lastMessage) => new(
        conv.Id,
        conv.JobId,
        conv.Job.Title,
        conv.ClientUserId,
        conv.ClientUser.FullName,
        conv.TradieUserId,
        conv.TradieUser.FullName,
        conv.LastMessageAt,
        unreadCount,
        lastMessage != null ? MapMessageToDto(lastMessage, lastMessage.SenderUser) : null,
        conv.CreatedAt);

    private static MessageDto MapMessageToDto(Message msg, User sender) => new(
        msg.Id,
        msg.ConversationId,
        msg.SenderUserId,
        sender.FullName,
        msg.Content,
        msg.IsRead,
        msg.ReadAt,
        msg.CreatedAt);

    #endregion
}
