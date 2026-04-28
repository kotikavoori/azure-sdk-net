// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Azure.Messaging.ServiceBus.Tests.Client
{
    public class ListMessageSessionsLiveTests : ServiceBusLiveTestBase
    {
        [Test]
        public async Task ListMessageSessions_Queue_ReturnsActiveSessions()
        {
            await using (var scope = await ServiceBusScope.CreateWithQueue(
                enablePartitioning: false, enableSession: true))
            {
                await using var client = new ServiceBusClient(
                    TestEnvironment.FullyQualifiedNamespace, TestEnvironment.Credential);

                await using var sender = client.CreateSender(scope.QueueName);
                var sessionIds = new[] { "list-test-1", "list-test-2", "list-test-3" };

                // Send a message to each session
                foreach (var sessionId in sessionIds)
                {
                    await sender.SendMessageAsync(new ServiceBusMessage($"msg for {sessionId}")
                    {
                        SessionId = sessionId
                    });
                }

                // List sessions with active messages
                var result = await client.GetMessageSessionsAsync(scope.QueueName);

                Assert.IsNotNull(result);
                Assert.IsInstanceOf<IReadOnlyList<string>>(result);
                foreach (var id in sessionIds)
                {
                    Assert.Contains(id, result.ToList());
                }
            }
        }

        [Test]
        public async Task ListMessageSessions_Queue_EmptyReturnsEmpty()
        {
            await using (var scope = await ServiceBusScope.CreateWithQueue(
                enablePartitioning: false, enableSession: true))
            {
                await using var client = new ServiceBusClient(
                    TestEnvironment.FullyQualifiedNamespace, TestEnvironment.Credential);

                // No messages sent; should return empty
                var result = await client.GetMessageSessionsAsync(scope.QueueName);

                Assert.IsNotNull(result);
                Assert.IsEmpty(result);
            }
        }

        [Test]
        public async Task ListMessageSessions_Subscription_ReturnsActiveSessions()
        {
            await using (var scope = await ServiceBusScope.CreateWithTopic(
                enablePartitioning: false, enableSession: true))
            {
                await using var client = new ServiceBusClient(
                    TestEnvironment.FullyQualifiedNamespace, TestEnvironment.Credential);

                await using var sender = client.CreateSender(scope.TopicName);
                var sessionIds = new[] { "sub-session-1", "sub-session-2" };

                foreach (var sessionId in sessionIds)
                {
                    await sender.SendMessageAsync(new ServiceBusMessage($"msg for {sessionId}")
                    {
                        SessionId = sessionId
                    });
                }

                var result = await client.GetMessageSessionsAsync(
                    scope.TopicName, scope.SubscriptionNames.First());

                Assert.IsNotNull(result);
                foreach (var id in sessionIds)
                {
                    Assert.Contains(id, result.ToList());
                }
            }
        }

        [Test]
        public async Task ListMessageSessions_WithUpdatedAfter()
        {
            await using (var scope = await ServiceBusScope.CreateWithQueue(
                enablePartitioning: false, enableSession: true))
            {
                await using var client = new ServiceBusClient(
                    TestEnvironment.FullyQualifiedNamespace, TestEnvironment.Credential);

                var beforeSend = DateTimeOffset.UtcNow;

                await using var sender = client.CreateSender(scope.QueueName);
                await sender.SendMessageAsync(new ServiceBusMessage("time-filtered msg")
                {
                    SessionId = "time-filter-session"
                });

                var result = await client.GetMessageSessionsAsync(
                    scope.QueueName, beforeSend);

                Assert.IsNotNull(result);
                Assert.Contains("time-filter-session", result.ToList());
            }
        }
    }
}
