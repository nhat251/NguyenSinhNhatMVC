using DataAccessObjects.Entities;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services.Implementations
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;



        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public List<Tag> GetAllTags()
            => _tagRepository.GetAllTags();

        public Tag GetTagById(int id)
            => _tagRepository.GetTagById(id);

        public List<Tag> GetTagsByIds(List<int> tagIds)
            => _tagRepository.GetTagsByIds(tagIds);

        public List<Tag> SearchTags(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllTags();

            return _tagRepository.SearchTags(searchTerm);
        }

        public bool AddTag(Tag tag)
        {
            if (!ValidateTag(tag, out string errorMessage))
                throw new Exception(errorMessage);

            // Auto-generate ID if not provided
            if (tag.TagId == 0)
            {
                tag.TagId = GetNextTagId();
            }

            return _tagRepository.AddTag(tag);
        }

        public bool UpdateTag(Tag tag)
        {
            if (!ValidateTag(tag, out string errorMessage))
                throw new Exception(errorMessage);

            return _tagRepository.UpdateTag(tag);
        }

        public bool DeleteTag(int id)
            => _tagRepository.DeleteTag(id);

        public int GetNextTagId()
            => _tagRepository.GetNextTagId();

        public List<Tag> GetTagsByNewsArticleId(string newsArticleId)
            => _tagRepository.GetTagsByNewsArticleId(newsArticleId);

        public bool ValidateTag(Tag tag, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validate Tag Name
            if (string.IsNullOrWhiteSpace(tag.TagName))
            {
                errorMessage = "Tag name is required.";
                return false;
            }

            if (tag.TagName.Length > 50)
            {
                errorMessage = "Tag name cannot exceed 50 characters.";
                return false;
            }

            // Validate Note
            if (!string.IsNullOrWhiteSpace(tag.Note) && tag.Note.Length > 400)
            {
                errorMessage = "Tag note cannot exceed 400 characters.";
                return false;
            }

            return true;
        }
    }
}