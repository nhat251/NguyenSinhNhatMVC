using DataAccessObjects.Entities;
using Repositories.Interfaces;
using DataAccessObjects.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations
{
    public class TagRepository : ITagRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public TagRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public List<Tag> GetAllTags()
            => _context.Tags.ToList();

        public Tag GetTagById(int id)
            => _context.Tags.FirstOrDefault(t => t.TagId == id);

        public List<Tag> GetTagsByIds(List<int> tagIds)
            => _context.Tags.Where(t => tagIds.Contains(t.TagId)).ToList();

        public List<Tag> SearchTags(string searchTerm)
            => _context.Tags.Where(t => t.TagName.Contains(searchTerm)).ToList();

        public bool AddTag(Tag tag)
        {
            try
            {
                _context.Tags.Add(tag);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"AddTag failed: {ex.Message}");
            }
        }

        public bool UpdateTag(Tag tag)
        {
            try
            {
                var existing = _context.Tags.Find(tag.TagId);
                if (existing == null) return false;
                _context.Entry(existing).CurrentValues.SetValues(tag);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"UpdateTag failed: {ex.Message}");
            }
        }

        public bool DeleteTag(int id)
        {
            try
            {
                var tag = _context.Tags.Find(id);
                if (tag == null) return false;
                _context.Tags.Remove(tag);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"DeleteTag failed: {ex.Message}");
            }
        }

        public int GetNextTagId()
        {
            var tags = GetAllTags();
            if (!tags.Any())
                return 1;
            return tags.Max(t => t.TagId) + 1;
        }

        public List<Tag> GetTagsByNewsArticleId(string newsArticleId)
        {
            var newsArticle = _context.NewsArticles
                .Include(n => n.Tags)
                .FirstOrDefault(n => n.NewsArticleId == newsArticleId);
            return newsArticle?.Tags?.ToList() ?? new List<Tag>();
        }
    }
}