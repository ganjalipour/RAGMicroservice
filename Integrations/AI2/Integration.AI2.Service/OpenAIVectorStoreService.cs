using OpenAI;
using OpenAI.Files;
using OpenAI.VectorStores;

public class OpenAIVectorStoreService
{
    private readonly OpenAIClient _client;

    public OpenAIVectorStoreService(IConfiguration config)
    {
        _client = new OpenAIClient(
            config["OpenAI:ApiKey"]);
    }

    public async Task<string> CreateVectorStoreAsync(string name)
    {

        VectorStoreClient vectorStoreClient =
            _client.GetVectorStoreClient();

        VectorStore vectorStore = await vectorStoreClient.CreateVectorStoreAsync(
                new VectorStoreCreationOptions
                {
                    Name = name
                });

        return vectorStore.Id;
    }

    public async Task<string> UploadFileAsync(string filePath)
    {
        var fileClient = _client.GetOpenAIFileClient();

        var file = await fileClient.UploadFileAsync(
            filePath,
            FileUploadPurpose.Assistants);

        return file.Value.Id;
    }
    public async Task AddFileToVectorStoreAsync(string vectorStoreId,
    string fileId)
    {
        var vectorStoreClient = _client.GetVectorStoreClient();

        await vectorStoreClient.AddFileToVectorStoreAsync(
            vectorStoreId,
            fileId);
    }

    public async Task AddFilesAsync(string vectorStoreId, IEnumerable<string> paths)
    {
        var fileClient =
            _client.GetOpenAIFileClient();

        var vectorStoreClient =
            _client.GetVectorStoreClient();

        foreach (var path in paths)
        {
            var file =
                await fileClient.UploadFileAsync(
                    path,
                    FileUploadPurpose.Assistants);

            await vectorStoreClient.AddFileToVectorStoreAsync(
                    vectorStoreId,
                    file.Value.Id);
        }
    }



}