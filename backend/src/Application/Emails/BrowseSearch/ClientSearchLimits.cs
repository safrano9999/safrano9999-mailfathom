// Copyright © 2026 Krzysztof Kasprowicz
// Licensed under the GNU Affero General Public License, Version 3. See LICENSE in the project root for license information.
// Project repository: https://github.com/fathomise/MailFathom

namespace MailFathom.Application.Emails.BrowseSearch;

/// <summary>Deployment bound on ranked mail returned by the HTTP client API.</summary>
public sealed class ClientSearchLimits
{
    /// <summary>Initializes the HTTP search page bound.</summary>
    /// <param name="maximum">The maximum number of results a caller may request.</param>
    public ClientSearchLimits(int maximum)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximum);
        // A page asks for one extra result to decide whether to issue a cursor.
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maximum, int.MaxValue - 1);
        this.Maximum = maximum;
    }

    /// <summary>Gets the maximum number of ranked results in a single response.</summary>
    public int Maximum { get; }
}
