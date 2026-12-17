using Npgsql;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace VatanAI.Integration.AI2.Service;

[AutoRegister]
public class RetrievalService
{
    private readonly string _connectionString;
    private readonly EmbeddingService _embedding;
    private readonly AI2DbContext _aI2DbContext;

    public RetrievalService(
        IConfiguration config,
        EmbeddingService embedding, AI2DbContext aI2DbContext)
    {
        _connectionString = config.GetConnectionString("Postgres")!;
        _aI2DbContext = aI2DbContext;
        _embedding = embedding;
    }

    public async Task<List<Document>> SemanticSearchAsync(
        string query, int businessId,
        int topK = 5, List<SourceID>? sourceIDs = null, double threshold = 0.9)
    {
        query =
            PersianTextNormalizer.Normalize(query);

        var embedding =
            await _embedding.GenerateAsync(query, businessId);

        var vector = new Vector(embedding);

        IQueryable<Document> postgreQuery = _aI2DbContext.Documents.Where(x => x.BusinessId == businessId);

        if (sourceIDs != null) postgreQuery = postgreQuery.Where(x => sourceIDs.Contains(x.Source));


        postgreQuery = postgreQuery.Select(x => new
        {
            SelectedDocument = x,
            Distance = x.Embedding.CosineDistance(vector)
        })
        .Where(x => x.Distance < threshold)
        .OrderBy(x => x.Distance)
        .Take(topK).Select(x => x.SelectedDocument);

        return await postgreQuery.ToListAsync();
    }

    public async Task<List<Document>> HybridSearchAsync(
    string query, int businessId,
    int topK = 5)
    {
        query =
            PersianTextNormalizer.Normalize(query);

        var embedding =
            await _embedding.GenerateAsync(query, businessId);

        var vector =
            new Vector(embedding);

        return await _aI2DbContext.Documents

            .FromSqlInterpolated(
                    $"""
                SELECT *

                FROM documents

                ORDER BY

                (
                    1 - (embedding <=> {vector})
                ) * 0.7

                +

                ts_rank(
                    search_vector,
                    plainto_tsquery('simple', {query})
                ) * 0.3

                DESC

                LIMIT {topK}
                """)

            .ToListAsync();
    }

    public async Task<List<string>> SearchAsync(
        string query, int businessId,
        int topK = 3)
    {
        var embedding =
            await _embedding.GenerateAsync(query, businessId);

        await using var conn =
            new NpgsqlConnection(_connectionString);

        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            """
        SELECT content
        FROM documents
        ORDER BY embedding <=> @embedding
        LIMIT @topK
        """,
            conn);

        cmd.Parameters.AddWithValue(
            "embedding",
            new Vector(embedding));

        cmd.Parameters.AddWithValue(
            "topK",
            topK);

        var results = new List<string>();

        await using var reader =
            await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(
                reader.GetString(0));
        }

        return results;
    }
}
