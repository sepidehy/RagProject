using Microsoft.EntityFrameworkCore;
using RagProject.Application.Common;
using RagProject.Application.Documents;
using RagProject.Application.TextProcessing.Interfaces;
using RagProject.Domain;
using RagProject.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace RagProject.Infrastructure.Documents
{
    public class DocumentService : IDocumentService
    {
        private readonly AppDbContext _dbContext;
        private readonly IDocumentChunker _documentChunker;

        public DocumentService(AppDbContext dbContext, IDocumentChunker documentChunker)
        {
            _dbContext = dbContext;
            _documentChunker = documentChunker;

        }

        public async Task<Document> CreateAsync(string title, string content)
        {
            var document = new Document
            {
                Title = title,
                Content = content
            };
            var chunks = _documentChunker.Chunk(content);
            for(int i = 0; i < chunks.Count; i++)
            {
                document.Chunks.Add(new DocumentChunk
                { Content = chunks[i],
                ChunkIndex = i,
                Document = document});
            }

            _dbContext.Documents.Add(document);

            await _dbContext.SaveChangesAsync();

            return document;
        }

        public async Task<List<Document>> GetAllAsync()
        {
            return await _dbContext.Documents
            .AsNoTracking()
            .ToListAsync();
        }

        public async Task<PagedResult<Document>> SearchAsync(string query,int page ,int pageSize)
        {
            var queryable = _dbContext.Documents
                .AsNoTracking()
                .Where(d =>
                    d.Title.Contains(query) ||
                    d.Content.Contains(query));

            var totalCount = await queryable.CountAsync();

            var items =  await queryable
                .OrderBy(d => d.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Document> { Items = items , Page = page, PageSize = pageSize, TotalCount = totalCount};
                
        }
    }

}
