
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Gml.Dto.Files;
using Gml.Dto.Profile;

namespace Gml.Client.Helpers.Files;

public class WhiteListFolderDecorator : IFileUpdateHandler
{
    private readonly IFileUpdateHandler _handler;

    public WhiteListFolderDecorator(IFileUpdateHandler handler)
    {
        _handler = handler;
    }

    public async Task<FileValidationResult> ValidateFilesAsync(ProfileReadInfoDto profileInfo, string rootDirectory)
    {
        var result = await _handler.ValidateFilesAsync(profileInfo, rootDirectory);

        result.FilesToDelete = result.FilesToDelete.Where(file => !ExistsInWhiteList(profileInfo, file));

        result.FilesToUpdate = result.FilesToUpdate.Where(file =>
        {
            var fullPath = Path.Combine(rootDirectory, SystemIoProcedures.NormalizePath(file.Directory));

            return FileNotExists(fullPath) || !ExistsInWhiteList(profileInfo, file);
        });

        return result;
    }

    private static bool ExistsInWhiteList(ProfileReadInfoDto profileInfo, ProfileFileReadDto file)
    {
        return profileInfo.WhiteListFolders.Any(folder =>
            SystemIoProcedures.NormalizePath(file.Directory).StartsWith(
                SystemIoProcedures.NormalizePath(Path.Combine(profileInfo.ReleativePath, folder.Path)),
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool FileNotExists(string fullPath)
    {
        return !File.Exists(fullPath);
    }
}
