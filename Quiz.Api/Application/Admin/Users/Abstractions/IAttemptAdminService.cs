using Quiz.Api.Contracts.Attempts;
using Quiz.Api.Contracts.Common;

namespace Quiz.Api.Application.Admin.Attempts;

public interface IAttemptAdminService
{
    Task<PagedResultDto<AttemptListItemDto>> ListAsync(AttemptListQuery q);
}