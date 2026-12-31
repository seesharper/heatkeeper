using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using CQRS.Command.Abstractions;
using HeatKeeper.Abstractions.Transactions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace HeatKeeper.Server.WebApi.Tests.Transactions;

public class TransactionalCommandHandlerTests
{
    private readonly List<string> _events = [];
    private readonly TransactionCompletion _transactionCompletion = new();
    private readonly Mock<IDbConnection> _connection = new();

    public TransactionalCommandHandlerTests()
    {
        var transaction = new Mock<IDbTransaction>();
        transaction.Setup(t => t.Commit()).Callback(() => _events.Add("commit"));
        _connection.Setup(c => c.BeginTransaction()).Returns(transaction.Object);
    }

    [Fact]
    public async Task ShouldExecuteActionAfterCommit()
    {
        var handler = CreateHandler<string>(async _ =>
        {
            await _transactionCompletion.ExecuteAfterCommit(Record("action"));
            _events.Add("handled");
        });

        await handler.HandleAsync("command");

        _events.Should().Equal("handled", "commit", "action");
    }

    [Fact]
    public async Task ShouldExecuteActionFromNestedCommandAfterOutermostCommit()
    {
        var nested = CreateHandler<int>(_ => _transactionCompletion.ExecuteAfterCommit(Record("action")));
        var outer = CreateHandler<string>(async _ =>
        {
            await nested.HandleAsync(42);
            _events.Add("nested handled");
        });

        await outer.HandleAsync("command");

        _events.Should().Equal("commit", "nested handled", "commit", "action");
    }

    [Fact]
    public async Task ShouldDiscardActionWhenTransactionIsRolledBack()
    {
        var handler = CreateHandler<string>(async _ =>
        {
            await _transactionCompletion.ExecuteAfterCommit(Record("action"));
            throw new InvalidOperationException();
        });

        Func<Task> handle = () => handler.HandleAsync("command");

        await handle.Should().ThrowAsync<InvalidOperationException>();
        _events.Should().BeEmpty();

        // The discarded action isn't executed by the next transaction in the same scope.
        await CreateHandler<string>(_ => Task.CompletedTask).HandleAsync("command");
        _events.Should().Equal("commit");
    }

    [Fact]
    public async Task ShouldDiscardActionWhenNestedTransactionIsRolledBack()
    {
        // The outer transaction can't be committed when a nested one has been rolled back.
        var nested = CreateHandler<int>(async _ =>
        {
            await _transactionCompletion.ExecuteAfterCommit(Record("action"));
            throw new InvalidOperationException();
        });
        var outer = CreateHandler<string>(async _ =>
        {
            try
            {
                await nested.HandleAsync(42);
            }
            catch (InvalidOperationException)
            {
            }
        });

        await outer.HandleAsync("command");

        _events.Should().NotContain("action");
    }

    [Fact]
    public async Task ShouldExecuteActionRightAwayWithoutTransaction()
    {
        await _transactionCompletion.ExecuteAfterCommit(Record("action"));

        _events.Should().Equal("action");
    }

    private ICommandHandler<TCommand> CreateHandler<TCommand>(Func<TCommand, Task> handle)
        => new TransactionalCommandHandler<TCommand>(_connection.Object, new DelegateCommandHandler<TCommand>(handle), _transactionCompletion, NullLogger<TransactionalCommandHandler<TCommand>>.Instance);

    private Func<Task> Record(string name) => () =>
    {
        _events.Add(name);
        return Task.CompletedTask;
    };

    private sealed class DelegateCommandHandler<TCommand>(Func<TCommand, Task> handle) : ICommandHandler<TCommand>
    {
        public Task HandleAsync(TCommand command, CancellationToken cancellationToken = default) => handle(command);
    }
}
