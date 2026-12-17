using Pgvector;
using VatanAI.Integration.AI2.Service.DocumentParser;

namespace VatanAI.Integration.AI2.Service;

[AutoRegister(Lifetime = ServiceLifetime.Scoped)]
public class DocumentService
{
    private readonly string _connectionString;
    private readonly EmbeddingService _embedding;
    private readonly AI2DbContext _aI2DbContext;
    private readonly AIModelBasedParser _aimodelparser;

    public DocumentService(
        IConfiguration config,
        EmbeddingService embedding, AI2DbContext aI2DbContext, AIModelBasedParser aIModelBasedParser)
    {
        _aimodelparser = aIModelBasedParser;
        _connectionString =
            config.GetConnectionString("Postgres")!;

        _embedding = embedding;
        _aI2DbContext = aI2DbContext;
    }


    public async Task UpdateVectorDBAsync(string text,
    SourceID source, int businessId, bool saveChange = true)
    {
        var removelist = await _aI2DbContext.Documents.Where(x => x.Source == source && x.BusinessId == businessId).ToListAsync();
        _aI2DbContext.Documents.RemoveRange(removelist);

        var chunks = PersianChunker.Chunk(text);

        foreach (var chunk in chunks)
        {
            var normalized =
                PersianTextNormalizer.Normalize(chunk);

            var embedding =
                await _embedding.GenerateAsync(normalized, businessId);

            var document = new Document
            {
                Content = chunk,
                NormalizedContent = normalized,
                Source = source,
                Embedding = new Vector(embedding),
                BusinessId = businessId
            };

            _aI2DbContext.Documents.Add(document);
        }

        if (saveChange) await _aI2DbContext.SaveChangesAsync();

    }
    public async Task InsertContentToVectorDBAsync(
    string text,
    SourceID source, int businessId)
    {
        var chunks =
            PersianChunker.Chunk(text);

        foreach (var chunk in chunks)
        {
            var normalized =
                PersianTextNormalizer.Normalize(chunk);

            var embedding =
                await _embedding.GenerateAsync(normalized, businessId);

            var document = new Document
            {
                Content = chunk,
                NormalizedContent = normalized,
                Source = source,
                Embedding = new Vector(embedding),
                BusinessId = businessId
            };

            _aI2DbContext.Documents.Add(document);
        }

        await _aI2DbContext.SaveChangesAsync();

    }


    public async Task UpdateFileVectorDBAsync(
                        Stream stream,
                        string fileName,
                        SourceID source,
                        int businessId,
                        bool saveChange = true)
    {
        var removeList = await _aI2DbContext.Documents
            .Where(x => x.BusinessId == businessId &&
                        x.Source == source)
            .ToListAsync();

        _aI2DbContext.Documents.RemoveRange(removeList);

        var parser =
            DocumentParserFactory.Create(Path.GetExtension(fileName));

        var parsed =
            await parser.ParseAsync(stream);

        foreach (var section in parsed.Sections)
        {
            foreach (var chunk in ChunkService.Chunk(section))
            {
                var embeddingText =
                    ChunkBuilder.Build(chunk);

                var normalized =
                    PersianTextNormalizer.Normalize(embeddingText);

                var embedding =
                    await _embedding.GenerateAsync(
                        normalized,
                        businessId);

                _aI2DbContext.Documents.Add(new Document
                {
                    Content = chunk.Text,

                    NormalizedContent = normalized,

                    Source = source,

                    BusinessId = businessId,

                    Embedding = new Vector(embedding)

                    // در صورت داشتن این فیلدها
                    //Title = chunk.Title,
                    //Page = chunk.PageNumber,
                    //Sheet = chunk.SheetName,
                    //ChunkIndex = chunk.ChunkIndex
                });
            }
        }

        if (saveChange) await _aI2DbContext.SaveChangesAsync();
    }

    public async Task UpdateFileVectorDBwithAIModelAsync(
                    Stream stream,
                    string fileName,
                    SourceID source,
                    int businessId,
                    string objectkey,
                    bool saveChange = true)
    {
        //var removeList = await _aI2DbContext.Documents
        //    .Where(x => x.BusinessId == businessId &&
        //                x.Source == source)
        //    .ToListAsync();

        //_aI2DbContext.Documents.RemoveRange(removeList);

        var parsed = await _aimodelparser.ParseAsync(stream, fileName);

        foreach (var section in parsed.Sections)
        {
            foreach (var chunk in ChunkService.Chunk(section))
            {
                var embeddingText =
                    ChunkBuilder.Build(chunk);

                var normalized =
                    PersianTextNormalizer.Normalize(embeddingText);

                var embedding =
                    await _embedding.GenerateAsync(
                        normalized,
                        businessId);

                _aI2DbContext.Documents.Add(new Document
                {
                    Content = chunk.Text,

                    NormalizedContent = normalized,

                    Source = source,

                    BusinessId = businessId,

                    Embedding = new Vector(embedding),
                    ObjectKey = objectkey

                });
            }
        }

        if (saveChange) await _aI2DbContext.SaveChangesAsync();
    }


    public async Task DeleteFileVectorDBAsync(
                    string objectkey,
                    int businessId)
    {
        var removeList = await _aI2DbContext.Documents
            .Where(x => x.BusinessId == businessId &&
                        x.ObjectKey == objectkey)
            .ToListAsync();

        _aI2DbContext.Documents.RemoveRange(removeList);
        await _aI2DbContext.SaveChangesAsync();
    }

}

