#region "Header"

// File: SecretServiceStore.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.ComponentModel;
using System.Diagnostics;

#endregion

namespace Istarnova.Security.SecretService;

/// <summary>
///     Passwords and API keys in the Linux desktop's Secret Service (KWallet, GNOME Keyring) through libsecret's
///     <c>secret-tool</c>. An entry is stored as KWallet keeps one in its <c>Passwords</c> folder, named
///     <c>{applicationName}/{name}</c>, so <c>kwallet-query</c> sees what the application stores and the other way round.
///     A secret only travels through standard input and output, never through a command line. Without
///     <c>secret-tool</c> (another operating system, a server) every read finds nothing and every write reports false,
///     so the application asks again instead of failing.
/// </summary>
/// <param name="applicationName">The prefix of every entry, usually the application's lower-case id.</param>
/// <param name="executable">The <c>secret-tool</c> to run; another one only for tests.</param>
public sealed class SecretServiceStore(string applicationName, string executable = "secret-tool")
{
    // ponytail: secret-tool instead of the Secret Service D-Bus protocol, which would need a D-Bus library; talk
    // D-Bus directly when a system without libsecret has to be supported.

    #region "Constants"

    private const string Folder = "Passwords";

    #endregion

    #region "Properties"

    /// <summary>
    ///     The prefix of every entry.
    /// </summary>
    public string ApplicationName { get; } = applicationName;

    #endregion

    #region "Methods"

    /// <summary>
    ///     The full entry name of a secret, as KWallet shows it: <c>{applicationName}/{name}</c>.
    /// </summary>
    /// <param name="name">The secret's name within the application, e.g. a server's name.</param>
    public string EntryName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return $"{ApplicationName}/{name}";
    }

    /// <summary>
    ///     Reads a secret.
    /// </summary>
    /// <param name="name">The secret's name within the application.</param>
    /// <param name="cancellationToken">Cancels the lookup.</param>
    /// <returns>The secret; <see langword="null" /> when there is none, or no Secret Service.</returns>
    public async Task<string?> ReadAsync(string name, CancellationToken cancellationToken = default)
    {
        var (exitCode, output) = await RunAsync(["lookup", "server", Folder, "user", EntryName(name)], null,
            cancellationToken);

        return exitCode == 0 && output.Length > 0
            ? output
            : null;
    }

    /// <summary>
    ///     Stores a secret, replacing an existing one.
    /// </summary>
    /// <param name="name">The secret's name within the application.</param>
    /// <param name="secret">The secret.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns><see langword="false" /> when there is no Secret Service; the application asks again next time then.</returns>
    public async Task<bool> WriteAsync(string name, string secret, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);

        var entry = EntryName(name);
        var (exitCode, _) = await RunAsync(
            ["store", $"--label={Folder}/{entry}", "server", Folder, "user", entry, "type", "plaintext", "xdg:schema",
                "org.qt.keychain"],
            secret,
            cancellationToken);

        return exitCode == 0;
    }

    /// <summary>
    ///     Removes a secret; nothing happens when there is none.
    /// </summary>
    /// <param name="name">The secret's name within the application.</param>
    /// <param name="cancellationToken">Cancels the removal.</param>
    public async Task DeleteAsync(string name, CancellationToken cancellationToken = default)
        => await RunAsync(["clear", "server", Folder, "user", EntryName(name)], null, cancellationToken);

    private async Task<(int ExitCode, string Output)> RunAsync(string[] arguments, string? input,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo(executable)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        try
        {
            using var process = Process.Start(startInfo);

            if (process is null)
            {
                return (-1, string.Empty);
            }

            if (input is not null)
            {
                await process.StandardInput.WriteAsync(input.AsMemory(), cancellationToken);
            }

            process.StandardInput.Close();

            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);

            return (process.ExitCode, output);
        }
        catch (Win32Exception)
        {
            // secret-tool is not installed.
            return (-1, string.Empty);
        }
    }

    #endregion
}
