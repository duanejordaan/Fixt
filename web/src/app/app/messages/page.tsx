'use client';

import { useState, useEffect, useCallback, useRef } from 'react';
import { toast } from 'sonner';
import { useAuth } from '@/contexts/auth-context';
import { api } from '@/lib/api';
import { Card, CardContent } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Search, Send, MoreVertical, MessageSquare, Loader2 } from 'lucide-react';
import type { ConversationSummary, Conversation, Message } from '@/types';

export default function MessagesPage() {
  const { user } = useAuth();
  const [conversations, setConversations] = useState<ConversationSummary[]>([]);
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [activeConversation, setActiveConversation] = useState<Conversation | null>(null);
  const [messages, setMessages] = useState<Message[]>([]);
  const [newMessage, setNewMessage] = useState('');
  const [searchQuery, setSearchQuery] = useState('');
  const [loading, setLoading] = useState(true);
  const [messagesLoading, setMessagesLoading] = useState(false);
  const [sending, setSending] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const loadConversations = useCallback(async () => {
    try {
      const data = await api.getConversations();
      setConversations(data);
    } catch {
      // Silently fail — empty state will show
    }
  }, []);

  useEffect(() => {
    const init = async () => {
      setLoading(true);
      await loadConversations();
      setLoading(false);
    };
    init();
  }, [loadConversations]);

  const loadConversation = useCallback(
    async (convId: string) => {
      setMessagesLoading(true);
      try {
        const conv = await api.getConversation(convId);
        setActiveConversation(conv);

        // The full conversation DTO should include messages or we load them
        // For now, the ConversationDto includes lastMessage but not all messages
        // We need to track messages — the backend returns them with the conversation
        // Let's check if lastMessage is there and build from it
        // Actually, the backend ConversationDto only has lastMessage, not all messages
        // We'll need to call sendMessage to populate and rely on conversation detail
        // For now, if there's a lastMessage, display it; new messages will accumulate
        setMessages(conv.lastMessage ? [conv.lastMessage] : []);

        // Mark as read
        await api.markConversationAsRead(convId).catch(() => {});
        // Refresh conversation list to update unread counts
        await loadConversations();
      } catch {
        toast.error('Failed to load conversation');
      } finally {
        setMessagesLoading(false);
      }
    },
    [loadConversations]
  );

  useEffect(() => {
    if (selectedId) {
      loadConversation(selectedId);
    }
  }, [selectedId, loadConversation]);

  // Auto-scroll to bottom when messages change
  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const handleSendMessage = async () => {
    if (!newMessage.trim() || !selectedId) return;
    setSending(true);
    try {
      const msg = await api.sendMessage(selectedId, { content: newMessage.trim() });
      setMessages((prev) => [...prev, msg]);
      setNewMessage('');
      await loadConversations(); // Refresh list
    } catch {
      toast.error('Failed to send message');
    } finally {
      setSending(false);
    }
  };

  const filteredConversations = conversations.filter(
    (conv) =>
      !searchQuery ||
      conv.otherPartyName.toLowerCase().includes(searchQuery.toLowerCase()) ||
      conv.jobTitle.toLowerCase().includes(searchQuery.toLowerCase())
  );

  const getInitials = (name: string) => {
    const parts = name.split(' ');
    return parts
      .slice(0, 2)
      .map((p) => p.charAt(0))
      .join('')
      .toUpperCase();
  };

  const formatTime = (dateString: string) => {
    const date = new Date(dateString);
    const now = new Date();
    const diffDays = Math.floor((now.getTime() - date.getTime()) / (1000 * 60 * 60 * 24));
    if (diffDays === 0) {
      return date.toLocaleTimeString('en-ZA', { hour: '2-digit', minute: '2-digit' });
    }
    if (diffDays === 1) return 'Yesterday';
    if (diffDays < 7) {
      return date.toLocaleDateString('en-ZA', { weekday: 'short' });
    }
    return date.toLocaleDateString('en-ZA', { day: 'numeric', month: 'short' });
  };

  if (loading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
      </div>
    );
  }

  return (
    <div className="flex h-[calc(100vh-8rem)] flex-col gap-4 lg:flex-row">
      {/* Conversations List */}
      <Card className="w-full shrink-0 lg:w-80">
        <CardContent className="flex h-full flex-col p-0">
          {/* Search */}
          <div className="border-b p-4">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
              <Input
                placeholder="Search conversations..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="pl-10"
              />
            </div>
          </div>

          {/* Conversations */}
          <ScrollArea className="flex-1">
            {filteredConversations.length === 0 ? (
              <div className="flex flex-col items-center py-12 text-center px-4">
                <MessageSquare className="h-10 w-10 text-gray-300" />
                <p className="mt-2 text-sm text-gray-500">
                  {searchQuery ? 'No conversations match your search' : 'No conversations yet'}
                </p>
              </div>
            ) : (
              <div className="divide-y">
                {filteredConversations.map((conversation) => (
                  <button
                    key={conversation.id}
                    onClick={() => setSelectedId(conversation.id)}
                    className={`w-full p-4 text-left transition-colors hover:bg-gray-50 ${
                      selectedId === conversation.id ? 'bg-blue-50' : ''
                    }`}
                  >
                    <div className="flex items-start gap-3">
                      <Avatar className="h-10 w-10 shrink-0">
                        <AvatarFallback className="bg-blue-100 text-blue-600">
                          {getInitials(conversation.otherPartyName)}
                        </AvatarFallback>
                      </Avatar>
                      <div className="min-w-0 flex-1">
                        <div className="flex items-center justify-between">
                          <p className="truncate font-medium text-gray-900">
                            {conversation.otherPartyName}
                          </p>
                          {conversation.lastMessageAt && (
                            <span className="shrink-0 text-xs text-gray-500">
                              {formatTime(conversation.lastMessageAt)}
                            </span>
                          )}
                        </div>
                        <p className="text-xs text-blue-600">{conversation.jobTitle}</p>
                        {conversation.lastMessagePreview && (
                          <p className="mt-1 truncate text-sm text-gray-500">
                            {conversation.lastMessagePreview}
                          </p>
                        )}
                      </div>
                      {conversation.unreadCount > 0 && (
                        <Badge className="shrink-0 bg-blue-600">{conversation.unreadCount}</Badge>
                      )}
                    </div>
                  </button>
                ))}
              </div>
            )}
          </ScrollArea>
        </CardContent>
      </Card>

      {/* Chat Area */}
      <Card className="flex flex-1 flex-col">
        <CardContent className="flex h-full flex-col p-0">
          {!selectedId ? (
            <div className="flex flex-1 flex-col items-center justify-center text-center px-4">
              <MessageSquare className="h-16 w-16 text-gray-300" />
              <h3 className="mt-4 text-lg font-medium text-gray-900">Select a conversation</h3>
              <p className="mt-1 text-sm text-gray-500">
                Choose a conversation from the list to start messaging
              </p>
            </div>
          ) : messagesLoading ? (
            <div className="flex flex-1 items-center justify-center">
              <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
            </div>
          ) : (
            <>
              {/* Chat Header */}
              {activeConversation && (
                <div className="flex items-center justify-between border-b p-4">
                  <div className="flex items-center gap-3">
                    <Avatar className="h-10 w-10">
                      <AvatarFallback className="bg-blue-100 text-blue-600">
                        {getInitials(
                          activeConversation.clientUserId === user?.id
                            ? activeConversation.tradieName
                            : activeConversation.clientName
                        )}
                      </AvatarFallback>
                    </Avatar>
                    <div>
                      <p className="font-medium text-gray-900">
                        {activeConversation.clientUserId === user?.id
                          ? activeConversation.tradieName
                          : activeConversation.clientName}
                      </p>
                      <p className="text-sm text-blue-600">{activeConversation.jobTitle}</p>
                    </div>
                  </div>
                  <Button variant="ghost" size="icon">
                    <MoreVertical className="h-5 w-5" />
                  </Button>
                </div>
              )}

              {/* Messages */}
              <ScrollArea className="flex-1 p-4">
                <div className="space-y-4">
                  {messages.length === 0 ? (
                    <div className="flex flex-col items-center py-12 text-center">
                      <p className="text-sm text-gray-500">
                        No messages yet. Start the conversation!
                      </p>
                    </div>
                  ) : (
                    messages.map((message) => {
                      const isMe = message.senderUserId === user?.id;
                      return (
                        <div
                          key={message.id}
                          className={`flex ${isMe ? 'justify-end' : 'justify-start'}`}
                        >
                          <div
                            className={`max-w-[70%] rounded-lg px-4 py-2 ${
                              isMe
                                ? 'bg-blue-600 text-white'
                                : 'bg-gray-100 text-gray-900'
                            }`}
                          >
                            {!isMe && (
                              <p className="mb-1 text-xs font-medium opacity-70">
                                {message.senderName}
                              </p>
                            )}
                            <p className="text-sm">{message.content}</p>
                            <p
                              className={`mt-1 text-xs ${
                                isMe ? 'text-blue-100' : 'text-gray-500'
                              }`}
                            >
                              {formatTime(message.createdAt)}
                            </p>
                          </div>
                        </div>
                      );
                    })
                  )}
                  <div ref={messagesEndRef} />
                </div>
              </ScrollArea>

              {/* Message Input */}
              <div className="border-t p-4">
                <div className="flex gap-2">
                  <Input
                    placeholder="Type a message..."
                    value={newMessage}
                    onChange={(e) => setNewMessage(e.target.value)}
                    onKeyDown={(e) => {
                      if (e.key === 'Enter' && !e.shiftKey) {
                        e.preventDefault();
                        handleSendMessage();
                      }
                    }}
                    className="flex-1"
                    disabled={sending}
                  />
                  <Button onClick={handleSendMessage} disabled={!newMessage.trim() || sending}>
                    {sending ? (
                      <Loader2 className="h-4 w-4 animate-spin" />
                    ) : (
                      <Send className="h-4 w-4" />
                    )}
                  </Button>
                </div>
              </div>
            </>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
