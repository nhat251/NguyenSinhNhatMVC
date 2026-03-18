using DataAccessObjects.Entities;

namespace Repositories.Interfaces
{
    public interface ITagRepository
    {
        List<Tag> GetAllTags();
        Tag GetTagById(int id);
        List<Tag> GetTagsByIds(List<int> tagIds);
        List<Tag> SearchTags(string searchTerm);
        bool AddTag(Tag tag);
        bool UpdateTag(Tag tag);
        bool DeleteTag(int id);
        int GetNextTagId();
        List<Tag> GetTagsByNewsArticleId(string newsArticleId);
    }
}