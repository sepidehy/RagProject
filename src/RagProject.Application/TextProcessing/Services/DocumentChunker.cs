using RagProject.Application.TextProcessing.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RagProject.Application.TextProcessing.Services
{
    public class DocumentChunker : IDocumentChunker
    {
        private const int ChunkSize = 1000;
        private const int Overlap = 150;

        public List<string> Chunk(string text)
        {
            var chunks = new List<string>();
            if (string.IsNullOrEmpty(text))
                return chunks;
            if (text.Length <= ChunkSize)
                return [text];

            chunks.Add(text.Substring(0, ChunkSize));

            for (int i = 1; ((i*ChunkSize)-(i*Overlap)) < text.Length; i++)
            {
                int c = (i * ChunkSize) - (i * Overlap);

                int remainingLength = text.Length - c;
                int currentChunkLength = Math.Min(ChunkSize, remainingLength);

                chunks.Add(text.Substring(c, currentChunkLength));
            }

            return chunks;
        }
    }
}
