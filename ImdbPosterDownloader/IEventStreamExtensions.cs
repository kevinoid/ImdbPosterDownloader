// <copyright file="IEventStreamExtensions.cs" company="Kevin Locke">
// Copyright 2019-2026 Kevin Locke.  All rights reserved.
// </copyright>

namespace ImdbPosterDownloader;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using OpenQA.Selenium.BiDi;

/// <summary>
/// Extension methods for <see cref="IEventStream{T}" />.
/// </summary>
internal static class IEventStreamExtensions
{
    /// <summary>
    /// Reads a single event from an <see cref="IEventStream{TEventArgs}"/> with
    /// a given timeout and <see cref="CancellationToken"/>.
    /// </summary>
    /// <typeparam name="TEventArgs">Type of events to read.</typeparam>
    /// <param name="stream">Event stream from which to read.</param>
    /// <param name="timeout">Maximum time to read.</param>
    /// <param name="cancellationToken">Token to cancel reading.</param>
    /// <returns>The next event from <paramref name="stream"/>.</returns>
    /// <exception cref="TimeoutException">If <paramref name="timeout"/> elapses
    /// before an event is read.</exception>
    public static async Task<TEventArgs> ReadWithTimeoutAsync<TEventArgs>(
        this IEventStream<TEventArgs> stream,
        TimeSpan timeout,
        CancellationToken cancellationToken)
        where TEventArgs : OpenQA.Selenium.BiDi.EventArgs
    {
        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        return await stream.ReadAllAsync(linkedSource.Token)
            .FirstAsync(linkedSource.Token)
            .AsTask()
            .WaitCancelAsync(timeout, linkedSource)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single event matching a given predicate from an
    /// <see cref="IEventStream{TEventArgs}"/> with a given timeout and
    /// <see cref="CancellationToken"/>.
    /// </summary>
    /// <typeparam name="TEventArgs">Type of events to read.</typeparam>
    /// <param name="stream">Event stream from which to read.</param>
    /// <param name="predicate">Predicate which the event must satisfy.</param>
    /// <param name="timeout">Maximum time to read.</param>
    /// <param name="cancellationToken">Token to cancel reading.</param>
    /// <returns>The next event from <paramref name="stream"/> for which
    /// <paramref name="predicate"/> returns <c>true</c>.</returns>
    /// <exception cref="TimeoutException">If <paramref name="timeout"/> elapses
    /// before an event matching <paramref name="predicate"/> is
    /// read.</exception>
    public static async Task<TEventArgs> ReadFirstWithTimeoutAsync<TEventArgs>(
        this IEventStream<TEventArgs> stream,
        Func<TEventArgs, bool> predicate,
        TimeSpan timeout,
        CancellationToken cancellationToken)
        where TEventArgs : OpenQA.Selenium.BiDi.EventArgs
    {
        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        return await stream.ReadAllAsync(linkedSource.Token)
            .FirstAsync(predicate, linkedSource.Token)
            .AsTask()
            .WaitCancelAsync(timeout, linkedSource)
            .ConfigureAwait(false);
    }
}
