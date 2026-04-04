using BUCKET_API.CORE.DTOs.Other;
using BUCKET_API.CORE.Interfaces;
using BUCKET_API.DOMAIN.Entities;
using BUCKET_API.INFRASTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace BUCKET_API.INFRASTRUCTURE.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly DBContext _context;
        public FileRepository(DBContext context)
        {
            _context = context;
        }
        #region PublicMethods
        public async Task SaveFilesAsync(List<CreateDBFileDTO> files)
        {
            string[] systemNames = files
                .Select(x => x.system)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            string[] fileTypeNames = files
                .Select(x => x.fileType)
                .Where(files => !string.IsNullOrWhiteSpace(files))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var systems = await _context.FileSystem
                .AsNoTracking()
                .Where(s => systemNames.Contains(s.systemName))
                .Select(s => new { s.systemID, s.systemName })
                .ToListAsync();
            var fileTypes = await _context.FileType
                .AsNoTracking()
                .Where(ft => fileTypeNames.Contains(ft.fileTypeName))
                .Select(ft => new { ft.fileTypeID, ft.fileTypeName })
                .ToListAsync();
            var systemIdByName = systems
                     .GroupBy(x => x.systemName, StringComparer.OrdinalIgnoreCase)
                     .ToDictionary(g => g.Key, g => g.First().systemID, StringComparer.OrdinalIgnoreCase);
            var typeIdByName = fileTypes
                     .GroupBy(x => x.fileTypeName, StringComparer.OrdinalIgnoreCase)
                     .ToDictionary(g => g.Key, g => g.First().fileTypeID, StringComparer.OrdinalIgnoreCase);
            var filesEntities = files.Select(dto =>
            {
                return new FileEntity
                {
                    fileGUID = Guid.NewGuid(),
                    keyFilter = dto.keyFilter,
                    fileName = dto.fileName,
                    phisicalPath = dto.phisicalPath,
                    fileContentType = dto.fileContentType,
                    systemID = systemIdByName[dto.system],
                    fileTypeID = typeIdByName[dto.fileType],
                    FileType = null,
                    System = null
                };
            }).ToList();
            await _context.File.AddRangeAsync(filesEntities);
            await _context.SaveChangesAsync();
        }
        #endregion
        #region PrivateMethods
        #endregion
    }
}
