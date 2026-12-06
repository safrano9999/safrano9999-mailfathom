// Copyright © 2026 Krzysztof Kasprowicz
// Licensed under the GNU Affero General Public License, Version 3. See LICENSE in the project root for license information.
// Project repository: https://github.com/fathomise/MailFathom

namespace MailFathom.Application.Emails.Search;

/// <summary>Deployment-wide bound on ranked mail returned by MCP and the client API.</summary>
public sealed class RankedSearchLimits
{
    /// <summary>Initializes a bound that can safely be multiplied by the hybrid ranking depth.</summary>
    /// <param name="maximum">The maximum number of results a caller may request.</param>
    public RankedSearchLimits(int maximum)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximum);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maximum, int.MaxValue / 4);
        this.Maximum = maximum;
    }

    /// <summary>Gets the maximum number of ranked results in a single response.</summary>
    public int Maximum { get; }
}
