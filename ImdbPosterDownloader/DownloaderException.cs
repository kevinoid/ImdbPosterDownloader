// <copyright file="DownloaderException.cs" company="Kevin Locke">
// Copyright 2019-2026 Kevin Locke.  All rights reserved.
// </copyright>

namespace ImdbPosterDownloader;

using System;

/// <summary>
/// The exception that is thrown when an error prevents the downloader from
/// continuing.
/// </summary>
public class DownloaderException : Exception
{
    public DownloaderException()
    {
    }

    public DownloaderException(string message)
        : base(message)
    {
    }

    public DownloaderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
