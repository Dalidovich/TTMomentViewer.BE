using TTMomentViewer.BLL.DTOs;

namespace TTMomentViewer.BLL.Interfaces;

public interface IMomentService
{
    MomentDto? GetMoment(string momentId);

    PagedResult<MomentDto>? GetFolderMoments(string folderId, int page, int pageSize);

    PagedResult<MomentDto> SearchMoments(string query, int page, int pageSize);

    string? ResolveFilePath(string momentId);
}
