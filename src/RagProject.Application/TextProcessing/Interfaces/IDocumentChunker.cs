using System;
using System.Collections.Generic;
using System.Text;

namespace RagProject.Application.TextProcessing.Interfaces
{
    public interface IDocumentChunker
    {
        List<string> Chunk(string text);
    }
}
