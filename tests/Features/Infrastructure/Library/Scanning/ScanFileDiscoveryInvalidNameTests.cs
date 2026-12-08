/*
 * Listenarr - Audiobook Management System
 * Copyright (C) 2024-2026 Listenarr Contributors
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as published
 * by the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU Affero General Public License for more details.
 */
using Listenarr.Tests.Common;

namespace Listenarr.Tests.Features.Infrastructure.Library.Scanning;

[Trait("Name", "ScanFileDiscoveryInvalidNameTests")]
[Trait("Category", "Infrastructure")]
public sealed class ScanFileDiscoveryInvalidNameTests : BaseTests
{
    [Fact]
    public void HasUnrepresentableName_FileNameWithReplacementChar_ReturnsTrue()
    {
        Assert.True(ScanFileDiscovery.HasUnrepresentableName("/a/b/Spa\uFFFD-Spurt.mp3"));
    }

    [Fact]
    public void HasUnrepresentableName_CleanFileName_ReturnsFalse()
    {
        Assert.False(ScanFileDiscovery.HasUnrepresentableName("/a/b/Spa-Spurt.mp3"));
    }

    [Fact]
    public void HasUnrepresentableName_ReplacementCharOnlyInDirectory_ReturnsFalse()
    {
        Assert.False(ScanFileDiscovery.HasUnrepresentableName("/a/Spa\uFFFD/Spurt.mp3"));
    }
}
