/*
 * Listenarr - Audiobook Management System
 * Copyright (C) 2024-2026 Listenarr Contributors
 */
using Listenarr.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listenarr.Infrastructure.Library.Scanning
{
    public partial class UnmatchedScanProcessor
    {
        private static async Task<IReadOnlyDictionary<string, PathParsedMetadata>> ReadEmbeddedTagsForFilesAsync(
            IEnumerable<string> files,
            string ffprobePath,
            FileSystemPathSemantics semantics,
            IReadOnlyDictionary<string, string> fileObjectIdentities,
            ILogger logger,
            CancellationToken ct)
        {
            var result = new Dictionary<string, PathParsedMetadata>(semantics.Comparer);
            foreach (var file in files)
            {
                var canonicalFile = FileSystemPathIdentity.Canonicalize(
                    file,
                    semantics.Syntax);
                fileObjectIdentities.TryGetValue(
                    canonicalFile,
                    out var expectedPhysicalObjectIdentity);
                if (string.Equals(
                        expectedPhysicalObjectIdentity,
                        ScanFileDiscovery.PinnedPathOnlyIdentity,
                        StringComparison.Ordinal))
                {
                    expectedPhysicalObjectIdentity = null;
                }

                try
                {
                    using var lease =
                        PinnedAudiobookFileRegistrationLease.OpenForMetadataRead(
                            file,
                            expectedPhysicalObjectIdentity);
                    var tags = await PathMetadataParser.ReadEmbeddedTagsAsync(
                        lease.MetadataPath,
                        ffprobePath,
                        ct);
                    if (!lease.MatchesCurrentPublication())
                    {
                        throw new InvalidOperationException(
                            "The unmatched metadata candidate changed during embedded-tag extraction.");
                    }

                    result[file] = tags;
                }
                catch (Exception exception) when (
                    exception is not OperationCanceledException
                    && exception is IOException
                        or UnauthorizedAccessException
                        or InvalidOperationException)
                {
                    logger.LogWarning(
                        "Skipped embedded tags for unreadable unmatched file {Path} ({ExceptionType})",
                        LogRedaction.SanitizeFilePath(file),
                        exception.GetType().Name);
                }
            }

            return result;
        }
    }
}
