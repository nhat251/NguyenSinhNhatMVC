using DataAccessObjects.Entities;

namespace Services.Interfaces
{
    public interface ITagService
    {
        List<Tag> GetAllTags();
        Tag GetTagById(int id);
        List<Tag> GetTagsByIds(List<int> tagIds);
        List<Tag> SearchTags(string searchTerm);
        bool AddTag(Tag tag);
        bool UpdateTag(Tag tag);
        bool DeleteTag(int id);
        bool ValidateTag(Tag tag, out string errorMessage);
        int GetNextTagId();
        List<Tag> GetTagsByNewsArticleId(string newsArticleId);
    }
}